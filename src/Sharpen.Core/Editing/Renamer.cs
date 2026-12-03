using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Editing;

/// <summary>What Rename found at the caret: the name, or why it can't be renamed.</summary>
public sealed record RenameTarget(string Name, string? Problem)
{
    public bool CanRename => Problem is null;
}

/// <summary>The edits that rename a name everywhere it's used, or why the new name won't do.</summary>
public sealed record RenameResult(IReadOnlyList<TextEdit> Edits, string? Problem)
{
    public bool Succeeded => Problem is null;

    public static RenameResult Failed(string problem) => new([], problem);
}

/// <summary>
/// Rename everywhere: changes a name where it's declared and everywhere it's used, in every file, and leaves alone
/// anything else spelt the same. Overrides and interface implementations change with a method, a class's
/// constructors with the class, and a record's property with its parameter. A new name that would clash with
/// another, or quietly change what some code means, is refused.
/// </summary>
public sealed class Renamer(CompilationFactory factory)
{
    private const string NoName = "Put the cursor on a name, like a class, method or variable, to rename it.";

    public RenameTarget Find(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        return Prepare(sources, fileName, position, packages, cancellationToken, out _);
    }

    public RenameResult Rename(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        string newName,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(newName);

        newName = newName.Trim();
        var target = Prepare(sources, fileName, position, packages, cancellationToken, out var plan);
        if (plan is null)
        {
            return RenameResult.Failed(target.Problem ?? NoName);
        }

        if (ProblemWithName(newName) is { } problem)
        {
            return RenameResult.Failed(problem);
        }

        if (newName == plan.Name)
        {
            return new RenameResult([], null);
        }

        var edits = plan.Tokens.Select(t => new TextEdit(t.SyntaxTree!.FilePath, t.SpanStart, t.Span.Length, newName)).ToList();
        var breakage = Breakage(plan, sources, edits, newName, packages, cancellationToken);
        return breakage is null ? new RenameResult(edits, null) : RenameResult.Failed(breakage);
    }

    /// <summary>Why a new name won't do as a C# name, or null when it's fine.</summary>
    public static string? ProblemWithName(string name) =>
        name.Length == 0 ? "Type the new name."
        : SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? $"{name} is a C# keyword, so it can't be a name."
        : !SyntaxFacts.IsValidIdentifier(name) ? $"{name} isn't a name C# allows. Use letters, digits and _, with no spaces, and don't start with a digit."
        : null;

    // The name at the caret, or why it can't be renamed, with every place the same thing is written when it can.
    private RenameTarget Prepare(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages,
        CancellationToken cancellationToken,
        out Plan? plan)
    {
        plan = null;
        if (NameLookup.At(factory, sources, fileName, position, packages, cancellationToken) is not { } lookup
            || lookup.Symbol(cancellationToken) is not { } symbol)
        {
            return new RenameTarget(string.Empty, NoName);
        }

        var target = SameThing(symbol);
        var written = lookup.Token.ValueText;
        if (written != SimpleName(target) && !SyntaxFacts.IsPredefinedType(lookup.Token.Kind()))
        {
            // The caret is on var, an alias or an attribute's short name: a different word for the thing.
            return new RenameTarget(written, NoName);
        }

        var found = Occurrences(lookup, written, cancellationToken);
        var family = Family(target, found.Select(f => f.Symbol));
        if (family.FirstOrDefault(f => NameLookup.DeclarationOf(f) is null) is { } outsider)
        {
            var owner = NameLookup.Owner(outsider, packages);
            return new RenameTarget(written, SymbolEqualityComparer.Default.Equals(outsider, target)
                ? $"{written} is part of {owner}, so it can't be renamed here."
                : $"{written} overrides or implements one from {owner}, so it has to keep its name.");
        }

        plan = new Plan(lookup, written, [.. found.Where(f => family.Contains(f.Symbol)).Select(f => f.Token)]);
        return new RenameTarget(written, null);
    }

    // A name as it's written: an explicit interface implementation's symbol is called IDamageable.TakeDamage.
    private static string SimpleName(ISymbol symbol) => symbol.Name[(symbol.Name.LastIndexOf('.') + 1)..];

    // Every name spelt like the target in the learner's files, with what each one means.
    private static List<(SyntaxToken Token, ISymbol Symbol)> Occurrences(NameLookup lookup, string name, CancellationToken cancellationToken)
    {
        var found = new List<(SyntaxToken, ISymbol)>();
        foreach (var tree in lookup.UserTrees)
        {
            var model = lookup.Compilation.GetSemanticModel(tree);
            foreach (var token in tree.GetRoot(cancellationToken).DescendantTokens(descendIntoTrivia: true))
            {
                if (token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == name
                    && NameLookup.SymbolOf(model, token, cancellationToken) is { } symbol)
                {
                    found.Add((token, SameThing(symbol)));
                }
            }
        }

        return found;
    }

    // Constructors are renamed with their class, and an extension method called on a value is the method itself.
    private static ISymbol SameThing(ISymbol symbol) => symbol switch
    {
        IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Destructor } method =>
            method.ContainingType.OriginalDefinition,
        IMethodSymbol { ReducedFrom: { } extension } => extension.OriginalDefinition,
        _ => symbol.OriginalDefinition,
    };

    // The target and everything that has to keep the same name as it.
    private static HashSet<ISymbol> Family(ISymbol target, IEnumerable<ISymbol> candidates)
    {
        var family = new HashSet<ISymbol>(SymbolEqualityComparer.Default) { target };
        var others = candidates.Distinct(SymbolEqualityComparer.Default).ToList();
        for (var grew = true; grew;)
        {
            grew = false;
            foreach (var link in family.SelectMany(Links).ToList())
            {
                grew |= family.Add(link);
            }

            foreach (var other in others.Where(o => !family.Contains(o) && (Links(o).Any(family.Contains) || family.Any(f => SharesDeclaration(f, o)))))
            {
                grew |= family.Add(other);
            }
        }

        return family;
    }

    // What a method, property or event overrides or implements: the members it has to share its name with.
    private static IEnumerable<ISymbol> Links(ISymbol member)
    {
        if (member is not (IMethodSymbol or IPropertySymbol or IEventSymbol))
        {
            yield break;
        }

        ISymbol? overridden = member switch
        {
            IMethodSymbol method => method.OverriddenMethod,
            IPropertySymbol property => property.OverriddenProperty,
            IEventSymbol @event => @event.OverriddenEvent,
            _ => null,
        };
        if (overridden is not null)
        {
            yield return overridden.OriginalDefinition;
        }

        IEnumerable<ISymbol> explicitly = member switch
        {
            IMethodSymbol method => method.ExplicitInterfaceImplementations.Cast<ISymbol>(),
            IPropertySymbol property => property.ExplicitInterfaceImplementations.Cast<ISymbol>(),
            IEventSymbol @event => @event.ExplicitInterfaceImplementations.Cast<ISymbol>(),
            _ => [],
        };
        foreach (var implemented in explicitly)
        {
            yield return implemented.OriginalDefinition;
        }

        if (member.ContainingType is not { } type)
        {
            yield break;
        }

        foreach (var candidate in type.AllInterfaces.SelectMany(i => i.GetMembers(member.Name)))
        {
            if (SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(candidate)?.OriginalDefinition, member))
            {
                yield return candidate.OriginalDefinition;
            }
        }
    }

    // Two symbols declared by the same words, such as a record's parameter and the property it makes.
    private static bool SharesDeclaration(ISymbol first, ISymbol second) =>
        first.Locations.Any(l => l.IsInSource && second.Locations.Contains(l));

    // A rename mustn't break the code or change what it means. It can make two things share a name, or make a name
    // that was renamed, or one already spelt like the new name, refer to something else. Compiling the renamed code
    // and checking every name spelt like the new one catches both.
    private string? Breakage(
        Plan plan,
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<TextEdit> edits,
        string newName,
        ResolvedPackages? packages,
        CancellationToken cancellationToken)
    {
        var editsByFile = edits.GroupBy(e => e.FileName).ToDictionary(g => g.Key, g => g.OrderBy(e => e.Start).ToList());
        var renamed = sources
            .Select(s => editsByFile.TryGetValue(s.Name, out var fileEdits) ? s with { Text = TextEdit.Apply(s.Text, fileEdits) } : s)
            .ToList();
        var after = factory.Create(renamed, packages, cancellationToken, out var afterTrees);

        var before = plan.Lookup;
        if (NewError(before.Compilation, after, cancellationToken) is { } error)
        {
            return $"Renaming {plan.Name} to {newName} would break the code ({error}). Try another name.";
        }

        int StartBeforeRename(Location location) =>
            Before(location.SourceSpan.Start, editsByFile.GetValueOrDefault(location.SourceTree!.FilePath) ?? []);

        foreach (var afterTree in afterTrees)
        {
            var beforeTree = before.UserTrees.First(t => t.FilePath == afterTree.FilePath);
            var beforeRoot = beforeTree.GetRoot(cancellationToken);
            var beforeModel = before.Compilation.GetSemanticModel(beforeTree);
            var afterModel = after.GetSemanticModel(afterTree);
            var fileEdits = editsByFile.GetValueOrDefault(afterTree.FilePath) ?? [];
            foreach (var token in afterTree.GetRoot(cancellationToken).DescendantTokens(descendIntoTrivia: true))
            {
                if (!token.IsKind(SyntaxKind.IdentifierToken) || token.ValueText != newName)
                {
                    continue;
                }

                var beforeToken = beforeRoot.FindToken(Before(token.SpanStart, fileEdits), findInsideTrivia: true);
                if (NameLookup.SymbolOf(beforeModel, beforeToken, cancellationToken) is { } meant
                    && Meaning(meant, location => location.SourceSpan.Start) != Meaning(NameLookup.SymbolOf(afterModel, token, cancellationToken), StartBeforeRename))
                {
                    return $"{newName} is already used nearby, so renaming {plan.Name} to it would change what some of the code means. Try another name.";
                }
            }
        }

        return null;
    }

    // The first compiler error the renamed code has that the code before didn't.
    private static string? NewError(CSharpCompilation before, CSharpCompilation after, CancellationToken cancellationToken)
    {
        var known = Errors(before, cancellationToken).GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.Count());
        foreach (var error in Errors(after, cancellationToken))
        {
            if (known.TryGetValue(error.Id, out var count) && count > 0)
            {
                known[error.Id] = count - 1;
            }
            else
            {
                return error.GetMessage(CultureInfo.InvariantCulture);
            }
        }

        return null;
    }

    private static IEnumerable<Diagnostic> Errors(CSharpCompilation compilation, CancellationToken cancellationToken) =>
        compilation.GetDiagnostics(cancellationToken).Where(d => d.Severity == DiagnosticSeverity.Error);

    // What a name refers to, in a form that's the same before and after the rename: where it's declared in the
    // learner's files (as an offset in the text before the rename), or its full name when it comes from elsewhere.
    private static string Meaning(ISymbol? symbol, Func<Location, int> startBeforeRename)
    {
        if (symbol is null)
        {
            return string.Empty;
        }

        var same = SameThing(symbol);
        return NameLookup.DeclarationOf(same) is { } location
            ? $"{location.SourceTree!.FilePath}:{startBeforeRename(location)}"
            : same.ToDisplayString();
    }

    // Where an offset in a renamed file was before the rename. The edits are in order, and only ever change names.
    private static int Before(int offset, IReadOnlyList<TextEdit> edits)
    {
        var moved = 0;
        foreach (var edit in edits)
        {
            if (edit.Start + moved >= offset)
            {
                break;
            }

            moved += edit.NewText.Length - edit.Length;
        }

        return offset - moved;
    }

    // Everything Rename works out before the new name is known: the name, and every place the same thing is written.
    private sealed record Plan(NameLookup Lookup, string Name, IReadOnlyList<SyntaxToken> Tokens);
}
