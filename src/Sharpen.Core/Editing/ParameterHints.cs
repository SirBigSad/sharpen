using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Editing;

/// <summary>One way to call a method, in three parts: <c>void Console.WriteLine(</c>, the parameters, and <c>)</c>.</summary>
public sealed record CallSignature(string Prefix, IReadOnlyList<string> Parameters, string Suffix);

/// <summary>
/// The ways to call the method whose brackets the caret is in, which of them fits the call best, and which parameter
/// is being typed (counting from 0, so it can be past the last one).
/// </summary>
public sealed record ParameterHelp(IReadOnlyList<CallSignature> Signatures, int ActiveSignature, int ActiveParameter);

/// <summary>
/// Parameter hints: inside the brackets of a method call or a <c>new</c>, what goes in them. Works on unfinished code,
/// since the brackets are usually still being typed.
/// </summary>
public sealed class ParameterHints(CompilationFactory factory)
{
    /// <summary>The hints at the caret, or null when the caret isn't inside a call's brackets.</summary>
    public ParameterHelp? Find(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);

        var compilation = factory.Create(sources, packages, cancellationToken, out var userTrees);
        if (userTrees.FirstOrDefault(t => t.FilePath == fileName) is not { } tree)
        {
            return null;
        }

        // The token just before the caret: "(" or "," or the end of an argument being typed.
        var root = tree.GetRoot(cancellationToken);
        var token = root.FindToken(Math.Clamp(position, 0, root.FullSpan.End));
        if (position <= token.SpanStart)
        {
            token = token.GetPreviousToken();
        }

        var arguments = token.Parent?
            .AncestorsAndSelf()
            .OfType<ArgumentListSyntax>()
            .FirstOrDefault(list => Encloses(list, position));
        if (arguments?.Parent is not { } call)
        {
            return null;
        }

        var model = compilation.GetSemanticModel(tree);
        var methods = Candidates(model, call, cancellationToken)
            .Where(m => model.IsAccessible(position, m))
            .OrderBy(m => m.Parameters.Length)
            .ToList();
        if (methods.Count == 0)
        {
            return null;
        }

        var activeParameter = arguments.Arguments.GetSeparators().Count(comma => comma.SpanStart < position);
        return new ParameterHelp(
            [.. methods.Select(m => Describe(m, model, position))],
            BestFit(model, call, methods, activeParameter, cancellationToken),
            activeParameter);
    }

    // The caret is between the brackets: after "(" and up to ")", or anywhere after "(" while ")" is still missing.
    private static bool Encloses(ArgumentListSyntax list, int position) =>
        list.OpenParenToken.Span.End <= position && (list.CloseParenToken.IsMissing || position <= list.CloseParenToken.SpanStart);

    private static IEnumerable<IMethodSymbol> Candidates(SemanticModel model, SyntaxNode call, CancellationToken cancellationToken)
    {
        switch (call)
        {
            case InvocationExpressionSyntax invocation:
                var group = model.GetMemberGroup(invocation.Expression, cancellationToken).OfType<IMethodSymbol>().ToList();
                if (group.Count > 0)
                {
                    return group;
                }

                // Calling a delegate, such as an Action held in a variable: its Invoke method says what it takes.
                return model.GetTypeInfo(invocation.Expression, cancellationToken).Type is INamedTypeSymbol { DelegateInvokeMethod: { } invoke }
                    ? [invoke]
                    : [];
            case BaseObjectCreationExpressionSyntax creation:
                return model.GetTypeInfo(creation, cancellationToken).Type is INamedTypeSymbol type
                    ? type.InstanceConstructors.Where(c => !c.IsImplicitlyDeclared || type.InstanceConstructors.Length == 1)
                    : [];
            default:
                return [];
        }
    }

    // The overload the compiler picked, if the call is far enough along; otherwise the first with room for the arguments.
    private static int BestFit(SemanticModel model, SyntaxNode call, List<IMethodSymbol> methods, int activeParameter, CancellationToken cancellationToken)
    {
        if (model.GetSymbolInfo(call, cancellationToken).Symbol is IMethodSymbol chosen
            && methods.FindIndex(m => SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, chosen.OriginalDefinition)) is >= 0 and var index)
        {
            return index;
        }

        var roomy = methods.FindIndex(m => m.Parameters.Length > activeParameter || m.Parameters.LastOrDefault()?.IsParams == true);
        return Math.Max(roomy, 0);
    }

    private static CallSignature Describe(IMethodSymbol method, SemanticModel model, int position)
    {
        var type = method.ContainingType.ToMinimalDisplayString(model, position);
        // Extension methods and local functions are called by name alone, so they're shown that way.
        var owner = method.ReducedFrom is null && method.MethodKind != MethodKind.LocalFunction ? type + "." : string.Empty;
        var prefix = method.MethodKind == MethodKind.Constructor
            ? type
            : $"{method.ReturnType.ToMinimalDisplayString(model, position)} {owner}{method.Name}{TypeArguments(method, model, position)}";
        return new CallSignature(prefix + "(", [.. method.Parameters.Select(p => Describe(p, model, position))], ")");
    }

    private static string TypeArguments(IMethodSymbol method, SemanticModel model, int position) =>
        method.TypeArguments.Length == 0
            ? string.Empty
            : $"<{string.Join(", ", method.TypeArguments.Select(t => t.ToMinimalDisplayString(model, position)))}>";

    private static string Describe(IParameterSymbol parameter, SemanticModel model, int position)
    {
        var modifier = parameter.IsParams ? "params " : parameter.RefKind switch
        {
            RefKind.Ref => "ref ",
            RefKind.Out => "out ",
            RefKind.In => "in ",
            _ => string.Empty,
        };
        var text = $"{modifier}{parameter.Type.ToMinimalDisplayString(model, position)} {parameter.Name}";
        return parameter.HasExplicitDefaultValue ? $"{text} = {DefaultValue(parameter.ExplicitDefaultValue)}" : text;
    }

    private static string DefaultValue(object? value) => value switch
    {
        null => "null",
        string text => $"\"{text}\"",
        bool flag => flag ? "true" : "false",
        char character => $"'{character}'",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
    };
}
