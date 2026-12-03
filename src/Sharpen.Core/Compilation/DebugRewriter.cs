using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Sharpen.Core.Compilation;

/// <summary>
/// A place the debugger can stop: a statement, where it starts in the learner's file, the first line of its code,
/// and the variables that have a value there, in the order they're handed over when it stops. "this" stands for the
/// object a method belongs to.
/// </summary>
public sealed record DebugPoint(int Id, string FileName, int Line, int Column, string Code, IReadOnlyList<string> Variables);

/// <summary>
/// Makes the copy of a program that runs under the debugger: before every statement, a check whether to stop, and
/// if so a hand-over of every variable with a value there. It goes on the same line as the statement, so line
/// numbers never change, and the learner's code is never touched.
/// </summary>
internal sealed class DebugRewriter(SemanticModel model, List<DebugPoint> points) : CSharpSyntaxRewriter
{
    private const int MaxVariables = 40;

    private string FileName => model.SyntaxTree.FilePath;

    public override SyntaxNode? VisitBlock(BlockSyntax node)
    {
        var stops = node.Statements.Select(Stop).ToList();
        var visited = (BlockSyntax)base.VisitBlock(node)!;
        return visited.WithStatements(Interleave(visited.Statements, stops));
    }

    public override SyntaxNode? VisitSwitchSection(SwitchSectionSyntax node)
    {
        var stops = node.Statements.Select(Stop).ToList();
        var visited = (SwitchSectionSyntax)base.VisitSwitchSection(node)!;
        return visited.WithStatements(Interleave(visited.Statements, stops));
    }

    public override SyntaxNode? VisitCompilationUnit(CompilationUnitSyntax node)
    {
        var stops = node.Members.Select(member => member is GlobalStatementSyntax global ? Stop(global.Statement) : null).ToList();
        var visited = (CompilationUnitSyntax)base.VisitCompilationUnit(node)!;
        var members = new List<MemberDeclarationSyntax>();
        for (var i = 0; i < visited.Members.Count; i++)
        {
            if (stops[i] is { } stop)
            {
                members.Add(SyntaxFactory.GlobalStatement(stop.WithLeadingTrivia(visited.Members[i].GetLeadingTrivia())));
                members.Add(visited.Members[i].WithLeadingTrivia(SyntaxFactory.Space));
            }
            else
            {
                members.Add(visited.Members[i]);
            }
        }

        return visited.WithMembers(SyntaxFactory.List(members));
    }

    // A statement that isn't in a block, like the body of "if (ready) Go();", gets a block of its own to hold its stop.
    public override SyntaxNode? VisitIfStatement(IfStatementSyntax node) =>
        Embedded(node.Statement, (IfStatementSyntax)base.VisitIfStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitElseClause(ElseClauseSyntax node) =>
        Embedded(node.Statement, (ElseClauseSyntax)base.VisitElseClause(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitWhileStatement(WhileStatementSyntax node) =>
        Embedded(node.Statement, (WhileStatementSyntax)base.VisitWhileStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitDoStatement(DoStatementSyntax node) =>
        Embedded(node.Statement, (DoStatementSyntax)base.VisitDoStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitForStatement(ForStatementSyntax node) =>
        Embedded(node.Statement, (ForStatementSyntax)base.VisitForStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitForEachStatement(ForEachStatementSyntax node) =>
        Embedded(node.Statement, (ForEachStatementSyntax)base.VisitForEachStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitForEachVariableStatement(ForEachVariableStatementSyntax node) =>
        Embedded(node.Statement, (ForEachVariableStatementSyntax)base.VisitForEachVariableStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitUsingStatement(UsingStatementSyntax node) =>
        Embedded(node.Statement, (UsingStatementSyntax)base.VisitUsingStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitLockStatement(LockStatementSyntax node) =>
        Embedded(node.Statement, (LockStatementSyntax)base.VisitLockStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    public override SyntaxNode? VisitFixedStatement(FixedStatementSyntax node) =>
        Embedded(node.Statement, (FixedStatementSyntax)base.VisitFixedStatement(node)!, n => n.Statement, (n, s) => n.WithStatement(s));

    // The stop is worked out from the learner's statement; the block holds the visited one, all on its line.
    private T Embedded<T>(StatementSyntax body, T visited, Func<T, StatementSyntax> bodyOf, Func<T, StatementSyntax, T> withBody)
        where T : SyntaxNode
    {
        if (body is BlockSyntax || Stop(body) is not { } stop)
        {
            return visited;
        }

        var visitedBody = bodyOf(visited);
        var block = SyntaxFactory.Block(stop, visitedBody.WithoutTrivia().WithLeadingTrivia(SyntaxFactory.Space))
            .WithLeadingTrivia(visitedBody.GetLeadingTrivia())
            .WithTrailingTrivia(visitedBody.GetTrailingTrivia());
        return withBody(visited, block);
    }

    // The statements with each one's stop just before it, on its line, where it has one.
    private static SyntaxList<StatementSyntax> Interleave(SyntaxList<StatementSyntax> statements, List<StatementSyntax?> stops)
    {
        var result = new List<StatementSyntax>();
        for (var i = 0; i < statements.Count; i++)
        {
            if (stops[i] is { } stop)
            {
                result.Add(stop.WithLeadingTrivia(statements[i].GetLeadingTrivia()));
                result.Add(statements[i].WithLeadingTrivia(SyntaxFactory.Space));
            }
            else
            {
                result.Add(statements[i]);
            }
        }

        return SyntaxFactory.List(result);
    }

    // The check before a statement, with its point recorded, or null for statements that don't run, like a local
    // function, or that hold others, like a block.
    private StatementSyntax? Stop(StatementSyntax statement)
    {
        if (statement is BlockSyntax or LocalFunctionStatementSyntax or LabeledStatementSyntax or EmptyStatementSyntax)
        {
            return null;
        }

        var variables = VariablesAt(statement);
        var start = statement.GetLocation().GetLineSpan().StartLinePosition;
        var code = statement.ToString().Split('\n')[0].TrimEnd();
        var point = new DebugPoint(points.Count + 1, FileName, start.Line + 1, start.Character + 1, code, [.. variables.Select(v => v.Name)]);
        points.Add(point);

        var values = string.Join(", ", variables.Select(v => v.Code));
        return SyntaxFactory.ParseStatement(
            $"if (global::{DebugSource.HostTypeName}.ShouldStop({point.Id})) global::{DebugSource.HostTypeName}.Stop({point.Id}, new object?[] {{ {values} }});");
    }

    // Every parameter and local with a value before the statement, then "this" in an object's method, as the names
    // the learner sees and the code that reads them. Values that can't be handed over, like a Span, are left out.
    private List<(string Name, string Code)> VariablesAt(StatementSyntax statement)
    {
        var position = statement.SpanStart;
        var reachable = ReachableFunctions(position, out var hasThis);
        var flow = model.AnalyzeDataFlow(statement);
        var assigned = flow is { Succeeded: true } ? flow.DefinitelyAssignedOnEntry : [];

        var variables = model.LookupSymbols(position)
            .Where(symbol => symbol is ILocalSymbol or IParameterSymbol { IsThis: false }
                && reachable.Contains(symbol.ContainingSymbol, SymbolEqualityComparer.Default)
                && HasValue(symbol, assigned, position)
                && CanHandOver(TypeOf(symbol)))
            .OrderBy(symbol => symbol is IParameterSymbol ? 0 : 1)
            .ThenBy(symbol => symbol.Locations.FirstOrDefault()?.SourceSpan.Start ?? 0)
            .Take(MaxVariables)
            .Select(symbol => (symbol.Name, Code: Escaped(symbol.Name)))
            .ToList();
        if (hasThis)
        {
            variables.Add(("this", "this"));
        }

        return variables;
    }

    // The function the statement is in and, unless one of them is static, the ones around it, whose variables it can
    // read. Whether "this" can be read too: in a method of a class or struct that isn't static.
    private HashSet<ISymbol> ReachableFunctions(int position, out bool hasThis)
    {
        var reachable = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
        var symbol = model.GetEnclosingSymbol(position);
        var inFunction = false;
        while (symbol is IMethodSymbol { MethodKind: MethodKind.LambdaMethod or MethodKind.LocalFunction } function)
        {
            reachable.Add(function);
            if (function.IsStatic)
            {
                hasThis = false;
                return reachable;
            }

            inFunction = true;
            symbol = function.ContainingSymbol;
        }

        if (symbol is not null)
        {
            reachable.Add(symbol);
        }

        // A lambda or local function in a struct can't use "this", and a ref struct can't be handed over at all.
        var type = symbol?.ContainingType;
        hasThis = symbol is IMethodSymbol { IsStatic: false }
            && (type?.TypeKind == TypeKind.Class || (type is { TypeKind: TypeKind.Struct, IsRefLikeType: false } && !inFunction));
        return reachable;
    }

    // A parameter has its value from the start, except an out one, which, like a local, has one once it's assigned.
    // A local declared further on, a constant included, can't be read yet.
    private static bool HasValue(ISymbol symbol, ImmutableArray<ISymbol> assigned, int position) =>
        symbol is IParameterSymbol { RefKind: not RefKind.Out }
        || (assigned.Contains(symbol, SymbolEqualityComparer.Default) && symbol.Locations.All(l => l.SourceSpan.Start < position));

    private static ITypeSymbol? TypeOf(ISymbol symbol) => symbol switch
    {
        ILocalSymbol local => local.Type,
        IParameterSymbol parameter => parameter.Type,
        _ => null,
    };

    private static bool CanHandOver(ITypeSymbol? type) =>
        type is not null and not (IPointerTypeSymbol or IFunctionPointerTypeSymbol) && !type.IsRefLikeType;

    private static string Escaped(string name) =>
        SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : "@" + name;
}
