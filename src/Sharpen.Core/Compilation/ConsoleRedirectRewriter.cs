using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Sharpen.Core.Compilation;

/// <summary>
/// Points the parts of System.Console that need a real terminal (colours, clearing, the cursor, key presses, the
/// window and the beep) at Sharpen's console, which shows them in the app instead. It goes by what the code means,
/// not how it's written, so Console.Clear(), System.Console.Clear() and Clear() after <c>using static System.Console</c>
/// all work. Like the loop guard, it changes only the copy that runs, and never line numbers.
/// </summary>
internal sealed class ConsoleRedirectRewriter(SemanticModel model) : CSharpSyntaxRewriter
{
    private static readonly ExpressionSyntax SharpenConsole =
        SyntaxFactory.ParseExpression($"global::{SupportSource.ConsoleTypeName}");

    public override SyntaxNode? VisitMemberAccessExpression(MemberAccessExpressionSyntax node) =>
        IsRedirected(node)
            ? Redirect(node, node.Name.Identifier.ValueText)
            : base.VisitMemberAccessExpression(node);

    public override SyntaxNode? VisitIdentifierName(IdentifierNameSyntax node) =>
        IsRedirected(node)
            ? Redirect(node, node.Identifier.ValueText)
            : base.VisitIdentifierName(node);

    private bool IsRedirected(ExpressionSyntax node) =>
        model.GetSymbolInfo(node).Symbol is { ContainingType: { Name: "Console", ContainingNamespace.Name: "System" } } member
        && member.ContainingType.ContainingNamespace.ContainingNamespace is { IsGlobalNamespace: true }
        && SupportSource.RedirectedConsoleMembers.Contains(member.Name);

    private static MemberAccessExpressionSyntax Redirect(ExpressionSyntax node, string member) =>
        SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, SharpenConsole, SyntaxFactory.IdentifierName(member))
            .WithTriviaFrom(node);
}
