using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Sharpen.Core.Tests;

/// <summary>A piece of C# and the lesson that teaches it. No lesson before that one may use it in any of its code.</summary>
public sealed record CourseFeature(string Name, string LessonId, Func<SyntaxNode, bool>? Node = null, Func<SyntaxTrivia, bool>? Trivia = null);

/// <summary>
/// The C# the course teaches, and where. It's what lets lessons be written in parallel without one using something a
/// learner hasn't met yet: a writer checks here what's been taught by their lesson, and the tests check every program
/// and code block against it. Anything not listed is free to use once a lesson has explained it.
/// </summary>
public static class CourseVocabulary
{
    public static IReadOnlyList<CourseFeature> Features { get; } =
    [
        // 1.1 First steps
        new("Console.WriteLine", "1.1.1", Node: Call("Console", "WriteLine")),
        new("Console.Write", "1.1.3", Node: Call("Console", "Write")),
        new("/* */ comments", "1.1.5", Trivia: t => t.IsKind(SyntaxKind.MultiLineCommentTrivia)),

        // 1.2 Values and variables
        new("number literals", "1.2.1", Node: n => n.IsKind(SyntaxKind.NumericLiteralExpression)),
        new("arithmetic: + - * /", "1.2.2", Node: n => IsArithmetic(n) || n.IsKind(SyntaxKind.UnaryMinusExpression)),
        new("declaring a variable", "1.2.3", Node: n => n.IsKind(SyntaxKind.LocalDeclarationStatement)),
        new("string", "1.2.3", Node: Keyword(SyntaxKind.StringKeyword)),
        new("int", "1.2.4", Node: Keyword(SyntaxKind.IntKeyword)),
        new("assignment with =", "1.2.5", Node: n => n.IsKind(SyntaxKind.SimpleAssignmentExpression)),
        new("joining text with +", "1.2.7", Node: n => n is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.AddExpression } add && (IsText(add.Left) || IsText(add.Right))),
        new("string interpolation", "1.2.8", Node: n => n.IsKind(SyntaxKind.InterpolatedStringExpression)),
        new("+=, -=, *= and /=", "1.2.9", Node: Kinds(SyntaxKind.AddAssignmentExpression, SyntaxKind.SubtractAssignmentExpression, SyntaxKind.MultiplyAssignmentExpression, SyntaxKind.DivideAssignmentExpression)),
        new("++ and --", "1.2.9", Node: Kinds(SyntaxKind.PreIncrementExpression, SyntaxKind.PostIncrementExpression, SyntaxKind.PreDecrementExpression, SyntaxKind.PostDecrementExpression)),

        // 1.3 Talking to the player
        new("Console.ReadLine", "1.3.1", Node: Call("Console", "ReadLine")),
        new("??", "1.3.1", Node: n => n.IsKind(SyntaxKind.CoalesceExpression)),
        new("int.Parse", "1.3.2", Node: Call("int", "Parse")),
        new("double", "1.3.3", Node: n => Keyword(SyntaxKind.DoubleKeyword)(n) || IsLiteralOf<double>(n) || Call("double", "Parse")(n)),
        new("format specifiers: {x:F2}", "1.3.4", Node: n => n.IsKind(SyntaxKind.InterpolationFormatClause)),

        // 1.4 Making decisions
        new("bool, true and false", "1.4.1", Node: n => Keyword(SyntaxKind.BoolKeyword)(n) || n.IsKind(SyntaxKind.TrueLiteralExpression) || n.IsKind(SyntaxKind.FalseLiteralExpression)),
        new("comparison operators", "1.4.2", Node: Kinds(SyntaxKind.EqualsExpression, SyntaxKind.NotEqualsExpression, SyntaxKind.LessThanExpression, SyntaxKind.GreaterThanExpression, SyntaxKind.LessThanOrEqualExpression, SyntaxKind.GreaterThanOrEqualExpression)),
        new("if", "1.4.3", Node: n => n.IsKind(SyntaxKind.IfStatement)),
        new("else", "1.4.5", Node: n => n.IsKind(SyntaxKind.ElseClause)),
        new("else if", "1.4.6", Node: n => n is ElseClauseSyntax { Statement: IfStatementSyntax }),
        new("&&, || and !", "1.4.7", Node: Kinds(SyntaxKind.LogicalAndExpression, SyntaxKind.LogicalOrExpression, SyntaxKind.LogicalNotExpression)),
        new("int.TryParse and out arguments", "1.4.8", Node: n => Call("int", "TryParse")(n) || n is ArgumentSyntax { RefKindKeyword.RawKind: (int)SyntaxKind.OutKeyword }),
        new("ToUpper and ToLower", "1.4.9", Node: Member("ToUpper", "ToLower", "ToUpperInvariant", "ToLowerInvariant")),
        new("switch statements", "1.4.10", Node: n => n.IsKind(SyntaxKind.SwitchStatement) || (n is BreakStatementSyntax && Breaks(n) is SwitchSectionSyntax)),

        // 1.5 Repeating with loops
        new("while", "1.5.1", Node: n => n.IsKind(SyntaxKind.WhileStatement)),
        new("for", "1.5.3", Node: n => n.IsKind(SyntaxKind.ForStatement)),
        new("break out of a loop", "1.5.6", Node: n => n is BreakStatementSyntax && Breaks(n) is not SwitchSectionSyntax),
        new("continue", "1.5.6", Node: n => n.IsKind(SyntaxKind.ContinueStatement)),
        new("do-while", "1.5.7", Node: n => n.IsKind(SyntaxKind.DoStatement)),

        // 1.7 Methods: your own commands
        new("writing a method", "1.7.2", Node: n => n.IsKind(SyntaxKind.LocalFunctionStatement)),
        new("parameters", "1.7.3", Node: n => n is LocalFunctionStatementSyntax { ParameterList.Parameters.Count: > 0 }),
        new("return", "1.7.5", Node: n => n.IsKind(SyntaxKind.ReturnStatement)),
        new("methods with =>", "1.7.9", Node: n => n is LocalFunctionStatementSyntax { ExpressionBody: not null }),
        new("optional parameters and named arguments", "1.7.10", Node: n => n is ParameterSyntax { Default: not null } or ArgumentSyntax { NameColon: not null }),

        // 1.8 Arrays: many values, one name
        new("arrays and collection expressions", "1.8.1", Node: Kinds(SyntaxKind.ArrayType, SyntaxKind.CollectionExpression)),
        new("indexing with [ ] and new arrays", "1.8.2", Node: Kinds(SyntaxKind.ElementAccessExpression, SyntaxKind.ArrayCreationExpression, SyntaxKind.ImplicitArrayCreationExpression)),
        new("Length", "1.8.3", Node: Member("Length")),
        new("foreach", "1.8.5", Node: n => n.IsKind(SyntaxKind.ForEachStatement) || n.IsKind(SyntaxKind.ForEachVariableStatement)),
        new("Array.Sort, Reverse and IndexOf", "1.8.8", Node: Call("Array", null)),

        // 1.9 Working with text
        new("char", "1.9.1", Node: n => Keyword(SyntaxKind.CharKeyword)(n) || n.IsKind(SyntaxKind.CharacterLiteralExpression)),
        new("Trim", "1.9.2", Node: Member("Trim", "TrimStart", "TrimEnd")),
        new("Contains, StartsWith, EndsWith and IndexOf", "1.9.3", Node: Member("Contains", "StartsWith", "EndsWith", "IndexOf", "LastIndexOf")),
        new("Substring", "1.9.4", Node: Member("Substring")),
        new("Split and string.Join", "1.9.5", Node: n => Member("Split")(n) || Call("string", "Join")(n)),
        new("Replace", "1.9.6", Node: Member("Replace")),
        new("StringComparison", "1.9.7", Node: Name("StringComparison")),
        new("char methods", "1.9.8", Node: Call("char", null)),
        new("escape sequences", "1.9.9", Node: HasEscapeSequence),
        new("verbatim and raw strings", "1.9.10", Node: IsVerbatimOrRaw),
        new("padding and alignment", "1.9.11", Node: n => Member("PadLeft", "PadRight")(n) || n.IsKind(SyntaxKind.InterpolationAlignmentClause)),
        new("new and StringBuilder", "1.9.12", Node: n => Kinds(SyntaxKind.ObjectCreationExpression, SyntaxKind.ImplicitObjectCreationExpression)(n) || Name("StringBuilder")(n)),

        // 1.10 Numbers in depth
        new("% and %=", "1.10.1", Node: Kinds(SyntaxKind.ModuloExpression, SyntaxKind.ModuloAssignmentExpression)),
        new("Math", "1.10.3", Node: Name("Math")),
        new("long, short, byte and the other whole-number types", "1.10.4", Node: n =>
            Keywords(SyntaxKind.LongKeyword, SyntaxKind.ShortKeyword, SyntaxKind.ByteKeyword, SyntaxKind.SByteKeyword, SyntaxKind.UIntKeyword, SyntaxKind.ULongKeyword, SyntaxKind.UShortKeyword)(n)
            || IsLiteralOf<long>(n) || IsLiteralOf<uint>(n) || IsLiteralOf<ulong>(n)),
        new("float and decimal", "1.10.5", Node: n => Keywords(SyntaxKind.FloatKeyword, SyntaxKind.DecimalKeyword)(n) || IsLiteralOf<float>(n) || IsLiteralOf<decimal>(n)),
        new("checked and unchecked", "1.10.7", Node: Kinds(SyntaxKind.CheckedExpression, SyntaxKind.UncheckedExpression, SyntaxKind.CheckedStatement, SyntaxKind.UncheckedStatement)),
        new("MidpointRounding", "1.10.8", Node: Name("MidpointRounding")),
        new("const", "1.10.9", Node: n => n is LocalDeclarationStatementSyntax { IsConst: true } || (n is FieldDeclarationSyntax field && HasModifier(field.Modifiers, SyntaxKind.ConstKeyword))),
        new("hex, binary and digit separators", "1.10.9", Node: n => n is LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } literal
            && (literal.Token.Text.Contains('_') || literal.Token.Text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || literal.Token.Text.StartsWith("0b", StringComparison.OrdinalIgnoreCase))),
        new("bitwise and shift operators", "1.10.10", Node: Kinds(SyntaxKind.BitwiseAndExpression, SyntaxKind.BitwiseOrExpression, SyntaxKind.ExclusiveOrExpression, SyntaxKind.BitwiseNotExpression,
            SyntaxKind.LeftShiftExpression, SyntaxKind.RightShiftExpression, SyntaxKind.UnsignedRightShiftExpression, SyntaxKind.AndAssignmentExpression, SyntaxKind.OrAssignmentExpression,
            SyntaxKind.ExclusiveOrAssignmentExpression, SyntaxKind.LeftShiftAssignmentExpression, SyntaxKind.RightShiftAssignmentExpression, SyntaxKind.UnsignedRightShiftAssignmentExpression)),

        // 1.11 Types and conversions
        new("var", "1.11.2", Node: n => n is IdentifierNameSyntax { IsVar: true } name && name.Parent is VariableDeclarationSyntax or ForEachStatementSyntax or DeclarationExpressionSyntax),
        new("casts", "1.11.4", Node: n => n.IsKind(SyntaxKind.CastExpression)),
        new("Parse and TryParse on other types", "1.11.5", Node: n => n is InvocationExpressionSyntax
            {
                Expression: MemberAccessExpressionSyntax { Expression: PredefinedTypeSyntax type, Name.Identifier.Text: "Parse" or "TryParse" } access
            }
            && !(type.Keyword.IsKind(SyntaxKind.IntKeyword) || (type.Keyword.IsKind(SyntaxKind.DoubleKeyword) && access.Name.Identifier.Text == "Parse"))),
        new("Convert", "1.11.6", Node: Name("Convert")),
        new("Encoding", "1.11.8", Node: Name("Encoding")),
        new("ToString with a format", "1.11.9", Node: n => n is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "ToString" }, ArgumentList.Arguments.Count: > 0 }),
        new("CultureInfo", "1.11.10", Node: Name("CultureInfo")),

        // 1.12 More ways to decide
        new("?:", "1.12.1", Node: n => n.IsKind(SyntaxKind.ConditionalExpression)),
        new("switch expressions", "1.12.2", Node: n => n.IsKind(SyntaxKind.SwitchExpression)),
        new("is, and relational, and, or and not patterns", "1.12.3", Node: Kinds(SyntaxKind.IsPatternExpression, SyntaxKind.RelationalPattern, SyntaxKind.AndPattern, SyntaxKind.OrPattern, SyntaxKind.NotPattern)),

        // 1.13 Methods in depth
        new("static classes, static and public", "1.13.1", Node: n => n is MemberDeclarationSyntax member
            && (HasModifier(member.Modifiers, SyntaxKind.PublicKeyword) || HasModifier(member.Modifiers, SyntaxKind.StaticKeyword))),
        new("ref", "1.13.3", Node: n => n is ArgumentSyntax { RefKindKeyword.RawKind: (int)SyntaxKind.RefKeyword } || (n is ParameterSyntax parameter && HasModifier(parameter.Modifiers, SyntaxKind.RefKeyword))),
        new("out parameters", "1.13.4", Node: n => n is ParameterSyntax parameter && HasModifier(parameter.Modifiers, SyntaxKind.OutKeyword)),
        new("in and params", "1.13.5", Node: n => n is ParameterSyntax parameter && (HasModifier(parameter.Modifiers, SyntaxKind.InKeyword) || HasModifier(parameter.Modifiers, SyntaxKind.ParamsKeyword))),
        new("methods inside methods", "1.13.6", Node: n => n is LocalFunctionStatementSyntax && n.Ancestors().Any(a => a is LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax)),

        // 1.15 Arrays in depth
        new("spreads: ..", "1.15.1", Node: n => n.IsKind(SyntaxKind.SpreadElement)),
        new("^ and ranges", "1.15.2", Node: Kinds(SyntaxKind.IndexExpression, SyntaxKind.RangeExpression)),
        new("multidimensional arrays", "1.15.3", Node: n => n is ArrayRankSpecifierSyntax { Rank: > 1 }),
        new("jagged arrays", "1.15.4", Node: n => n is ArrayTypeSyntax { RankSpecifiers.Count: > 1 }),

        // 1.16 Enums and tuples
        new("enum", "1.16.1", Node: n => n.IsKind(SyntaxKind.EnumDeclaration)),
        new("[Flags]", "1.16.4", Node: n => n is AttributeSyntax { Name: IdentifierNameSyntax { Identifier.Text: "Flags" } }),
        new("tuples", "1.16.5", Node: Kinds(SyntaxKind.TupleType, SyntaxKind.TupleExpression)),
        new("deconstruction", "1.16.6", Node: n => n is DeclarationExpressionSyntax { Designation: ParenthesizedVariableDesignationSyntax }
            || n is AssignmentExpressionSyntax { Left: TupleExpressionSyntax }),

        // 1.17 Dates and times
        new("DateTime", "1.17.1", Node: Name("DateTime")),
        new("DateOnly and TimeOnly", "1.17.2", Node: Name("DateOnly", "TimeOnly")),
        new("TimeSpan", "1.17.3", Node: Name("TimeSpan")),
        new("DateTimeOffset", "1.17.4", Node: Name("DateTimeOffset")),
        new("TimeZoneInfo", "1.17.5", Node: Name("TimeZoneInfo")),
        new("TimeProvider", "1.17.7", Node: Name("TimeProvider")),

        // 1.18 How C# programs are built
        new("Main", "1.18.3", Node: n => n is MethodDeclarationSyntax { Identifier.Text: "Main" }),
        new("namespaces", "1.18.4", Node: Kinds(SyntaxKind.NamespaceDeclaration, SyntaxKind.FileScopedNamespaceDeclaration)),
        new("using directives", "1.18.5", Node: n => n.IsKind(SyntaxKind.UsingDirective)),
        new("global using", "1.18.6", Node: n => n is UsingDirectiveSyntax { GlobalKeyword.RawKind: (int)SyntaxKind.GlobalKeyword }),
        new("/// doc comments", "1.18.7", Trivia: t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)),

        // 2 Objects and the type system
        // A class that only holds Main is how 1.18.3 shows what top-level statements become, not a class of your own.
        new("classes of your own", "2.1.1", Node: n => n is ClassDeclarationSyntax klass && !HasModifier(klass.Modifiers, SyntaxKind.StaticKeyword)
            && !klass.Members.Any(m => m is MethodDeclarationSyntax { Identifier.Text: "Main" })),
        new("this", "2.1.8", Node: n => n.IsKind(SyntaxKind.ThisExpression)),
        new("private", "2.2.1", Node: n => n is MemberDeclarationSyntax member && HasModifier(member.Modifiers, SyntaxKind.PrivateKeyword)),
        new("readonly fields", "2.2.4", Node: n => n is FieldDeclarationSyntax field && HasModifier(field.Modifiers, SyntaxKind.ReadOnlyKeyword)),
        new("properties", "2.3.1", Node: n => n.IsKind(SyntaxKind.PropertyDeclaration)),
        new("init", "2.3.5", Node: n => n.IsKind(SyntaxKind.InitAccessorDeclaration)),
        new("constructors", "2.4.1", Node: n => n.IsKind(SyntaxKind.ConstructorDeclaration)),
        new("chaining constructors with this", "2.4.4", Node: n => n.IsKind(SyntaxKind.ThisConstructorInitializer)),
        new("object initializers", "2.4.5", Node: n => n.IsKind(SyntaxKind.ObjectInitializerExpression)),
        new("required", "2.4.6", Node: n => n is MemberDeclarationSyntax member && HasModifier(member.Modifiers, SyntaxKind.RequiredKeyword)),
        new("primary constructors", "2.4.7", Node: n => n is ClassDeclarationSyntax { ParameterList: not null } or StructDeclarationSyntax { ParameterList: not null }),
        new("nullable types: T?", "2.5.5", Node: n => n.IsKind(SyntaxKind.NullableType)),
        new("?. and ?[]", "2.5.7", Node: n => n.IsKind(SyntaxKind.ConditionalAccessExpression)),
        new("??=", "2.5.8", Node: n => n.IsKind(SyntaxKind.CoalesceAssignmentExpression)),
        new("the ! operator", "2.5.9", Node: n => n.IsKind(SyntaxKind.SuppressNullableWarningExpression)),
        new("static constructors", "2.6.4", Node: n => n is ConstructorDeclarationSyntax constructor && HasModifier(constructor.Modifiers, SyntaxKind.StaticKeyword)),
        new("inheritance", "2.8.1", Node: n => n is ClassDeclarationSyntax { BaseList: not null }),
        new("protected", "2.8.3", Node: n => n is MemberDeclarationSyntax member && HasModifier(member.Modifiers, SyntaxKind.ProtectedKeyword)),
        new("base(...)", "2.8.4", Node: n => n.IsKind(SyntaxKind.BaseConstructorInitializer) || n.IsKind(SyntaxKind.BaseExpression)),
        new("virtual and override", "2.8.5", Node: n => n is MemberDeclarationSyntax member
            && (HasModifier(member.Modifiers, SyntaxKind.VirtualKeyword) || HasModifier(member.Modifiers, SyntaxKind.OverrideKeyword))),
        new("abstract", "2.8.7", Node: n => n is MemberDeclarationSyntax member && HasModifier(member.Modifiers, SyntaxKind.AbstractKeyword)),
        new("sealed", "2.8.8", Node: n => n is MemberDeclarationSyntax member && HasModifier(member.Modifiers, SyntaxKind.SealedKeyword)),
        new("is with a type, and as", "2.9.4", Node: Kinds(SyntaxKind.DeclarationPattern, SyntaxKind.TypePattern, SyntaxKind.AsExpression)),
        new("interfaces", "2.10.1", Node: n => n.IsKind(SyntaxKind.InterfaceDeclaration)),
        new("explicit interface implementation", "2.10.7", Node: n => n is MethodDeclarationSyntax { ExplicitInterfaceSpecifier: not null } or PropertyDeclarationSyntax { ExplicitInterfaceSpecifier: not null }),
        new("structs", "2.11.3", Node: n => n.IsKind(SyntaxKind.StructDeclaration)),
        // Only structs and record structs can be readonly.
        new("readonly structs", "2.11.5", Node: n => n is TypeDeclarationSyntax type && HasModifier(type.Modifiers, SyntaxKind.ReadOnlyKeyword)),
        new("records", "2.12.1", Node: Kinds(SyntaxKind.RecordDeclaration, SyntaxKind.RecordStructDeclaration)),
        new("with", "2.12.3", Node: n => n.IsKind(SyntaxKind.WithExpression)),
        new("generic types and methods of your own", "2.13.1", Node: n => n.IsKind(SyntaxKind.TypeParameterList)),
        new("constraints: where", "2.13.5", Node: n => n.IsKind(SyntaxKind.TypeParameterConstraintClause)),
        new("operator overloading", "2.14.1", Node: n => n.IsKind(SyntaxKind.OperatorDeclaration)),
        new("conversion operators", "2.14.3", Node: n => n.IsKind(SyntaxKind.ConversionOperatorDeclaration)),
        new("indexers", "2.14.4", Node: n => n.IsKind(SyntaxKind.IndexerDeclaration)),
        new("extension methods", "2.16.1", Node: n => n is ParameterSyntax parameter && HasModifier(parameter.Modifiers, SyntaxKind.ThisKeyword)),
        new("partial", "2.16.3", Node: n => n is MemberDeclarationSyntax member && HasModifier(member.Modifiers, SyntaxKind.PartialKeyword)),
        new("internal and file", "2.16.6", Node: n => n is MemberDeclarationSyntax member
            && (HasModifier(member.Modifiers, SyntaxKind.InternalKeyword) || HasModifier(member.Modifiers, SyntaxKind.FileKeyword))),
        new("property and positional patterns", "2.17.3", Node: n => n.IsKind(SyntaxKind.RecursivePattern)),
        new("list patterns", "2.17.6", Node: n => n.IsKind(SyntaxKind.ListPattern)),

        // 3.1 to 3.3 Collections
        new("List<T>", "3.1.1", Node: Name("List")),
        new("Dictionary", "3.2.1", Node: Name("Dictionary")),
        new("HashSet", "3.2.6", Node: Name("HashSet")),
        new("SortedDictionary and SortedSet", "3.2.8", Node: Name("SortedDictionary", "SortedSet", "SortedList")),
        new("Queue", "3.3.1", Node: Name("Queue")),
        new("Stack", "3.3.2", Node: Name("Stack")),
        new("PriorityQueue", "3.3.3", Node: Name("PriorityQueue")),
        new("LinkedList", "3.3.4", Node: Name("LinkedList", "LinkedListNode")),
        new("immutable collections", "3.3.5", Node: n => Name("ImmutableArray", "ImmutableList", "ImmutableDictionary", "ImmutableHashSet")(n)
            || Member("ToImmutableArray", "ToImmutableList", "ToImmutableDictionary", "ToImmutableHashSet")(n)),
        new("frozen collections", "3.3.6", Node: n => Name("FrozenDictionary", "FrozenSet")(n) || Member("ToFrozenDictionary", "ToFrozenSet")(n)),

        // 3.4 Collection interfaces and iterators
        new("IEnumerable<T>", "3.4.1", Node: Name("IEnumerable", "IEnumerator")),
        new("ICollection<T> and IList<T>", "3.4.2", Node: Name("ICollection", "IList")),
        new("read-only collections", "3.4.3", Node: n => Name("IReadOnlyList", "IReadOnlyCollection", "IReadOnlyDictionary", "IReadOnlySet", "ReadOnlyCollection")(n)
            || Member("AsReadOnly")(n)),
        new("yield", "3.4.4", Node: Kinds(SyntaxKind.YieldReturnStatement, SyntaxKind.YieldBreakStatement)),
        new("out and in on type parameters", "3.4.8", Node: n => n is TypeParameterSyntax parameter && !parameter.VarianceKeyword.IsKind(SyntaxKind.None)),

        // 3.5 Delegates, 3.6 Lambdas and closures
        new("delegate types", "3.5.1", Node: n => n.IsKind(SyntaxKind.DelegateDeclaration)),
        new("Func and Action", "3.5.4", Node: Name("Func", "Action")),
        new("Predicate", "3.5.5", Node: Name("Predicate")),
        new("lambdas", "3.6.1", Node: Kinds(SyntaxKind.SimpleLambdaExpression, SyntaxKind.ParenthesizedLambdaExpression, SyntaxKind.AnonymousMethodExpression)),
        new("lambda parameters with modifiers or defaults", "3.6.4", Node: n => n is ParameterSyntax { Parent.Parent: LambdaExpressionSyntax } parameter
            && (parameter.Default is not null || parameter.Modifiers.Count > 0)),
        new("static lambdas", "3.6.8", Node: n => n is LambdaExpressionSyntax lambda && HasModifier(lambda.Modifiers, SyntaxKind.StaticKeyword)),

        // 3.7 Events
        new("events", "3.7.1", Node: n => n.IsKind(SyntaxKind.EventFieldDeclaration)),
        new("EventHandler and EventArgs", "3.7.4", Node: Name("EventHandler", "EventArgs")),
        new("event accessors: add and remove", "3.7.7", Node: n => n.IsKind(SyntaxKind.EventDeclaration)),

        // 3.8 and 3.9 LINQ. Names that Parts 1 and 2 use for methods of their own, such as Average, Order and Take, and
        // names other types share, such as First and Join, aren't listed: those lessons are trusted to teach them first.
        new("LINQ: Where", "3.8.1", Node: Member("Where")),
        new("LINQ: Select", "3.8.3", Node: Member("Select")),
        new("LINQ: OrderBy and ThenBy", "3.8.4", Node: Member("OrderBy", "OrderByDescending", "ThenBy", "ThenByDescending")),
        new("LINQ: FirstOrDefault, Single and the rest", "3.8.5", Node: Member("FirstOrDefault", "Single", "SingleOrDefault", "LastOrDefault")),
        new("LINQ: Any and All", "3.8.6", Node: Member("Any", "All")),
        new("LINQ: Sum, MinBy and MaxBy", "3.8.7", Node: Member("Sum", "MinBy", "MaxBy")),
        new("LINQ: Skip, TakeWhile and SkipWhile", "3.8.8", Node: Member("Skip", "TakeWhile", "SkipWhile")),
        new("LINQ: ToList", "3.8.9", Node: Member("ToList")),
        new("LINQ query syntax", "3.8.10", Node: n => n.IsKind(SyntaxKind.QueryExpression)),
        new("LINQ: SelectMany", "3.9.1", Node: Member("SelectMany")),
        new("LINQ: GroupBy", "3.9.2", Node: Member("GroupBy")),
        new("LINQ: GroupJoin, LeftJoin and RightJoin", "3.9.4", Node: Member("GroupJoin", "LeftJoin", "RightJoin")),
        new("LINQ: Distinct and set operators", "3.9.5", Node: Member("Distinct", "DistinctBy", "Union", "UnionBy", "Intersect", "IntersectBy", "Except", "ExceptBy")),
        new("LINQ: Zip and Chunk", "3.9.6", Node: Member("Zip", "Chunk")),
        new("LINQ: Aggregate", "3.9.7", Node: Member("Aggregate")),
        new("LINQ: ToDictionary and ToLookup", "3.9.8", Node: Member("ToDictionary", "ToLookup")),
        new("LINQ: CountBy and AggregateBy", "3.9.9", Node: Member("CountBy", "AggregateBy")),

        // 4.1 and 4.2 Exceptions and error handling
        new("try and catch", "4.1.2", Node: n => n.IsKind(SyntaxKind.TryStatement)),
        new("finally", "4.1.4", Node: n => n.IsKind(SyntaxKind.FinallyClause)),
        new("throw", "4.1.6", Node: Kinds(SyntaxKind.ThrowStatement, SyntaxKind.ThrowExpression)),
        new("exception filters: catch when", "4.1.8", Node: n => n.IsKind(SyntaxKind.CatchFilterClause)),
        new("argument checks: ThrowIfNull and the rest", "4.2.2", Node: Member(
            "ThrowIfNull", "ThrowIfNullOrEmpty", "ThrowIfNullOrWhiteSpace", "ThrowIfNegative", "ThrowIfZero", "ThrowIfNegativeOrZero",
            "ThrowIfGreaterThan", "ThrowIfGreaterThanOrEqual", "ThrowIfLessThan", "ThrowIfLessThanOrEqual", "ThrowIfEqual", "ThrowIfNotEqual")),
        new("UnreachableException", "4.2.4", Node: Name("UnreachableException")),

        // 4.4 Unit testing, with Sharpen's own xUnit
        new("[Fact] and Assert", "4.4.2", Node: n => Attribute("Fact")(n) || Name("Assert")(n)),
        new("[Theory] and [InlineData]", "4.4.6", Node: Attribute("Theory", "InlineData")),
        new("Assert.Throws", "4.4.7", Node: Member("Throws", "ThrowsAny", "ThrowsAsync")),

        // 4.6 IDisposable and resources
        new("IDisposable", "4.6.2", Node: Name("IDisposable")),
        new("using statements and declarations", "4.6.3", Node: n => n.IsKind(SyntaxKind.UsingStatement) || n is LocalDeclarationStatementSyntax { UsingKeyword.RawKind: (int)SyntaxKind.UsingKeyword }),
        new("finalizers", "4.6.6", Node: n => n.IsKind(SyntaxKind.DestructorDeclaration)),

        // 4.7 Files and folders
        new("Path", "4.7.1", Node: Call("Path", null)),
        new("File", "4.7.2", Node: Call("File", null)),
        new("Directory and DirectoryInfo", "4.7.4", Node: n => Call("Directory", null)(n) || Name("DirectoryInfo")(n)),
        new("streams", "4.7.7", Node: Name("Stream", "FileStream", "MemoryStream")),
        new("StreamReader and StreamWriter", "4.7.8", Node: Name("StreamReader", "StreamWriter")),
        new("BinaryReader and BinaryWriter", "4.7.9", Node: Name("BinaryReader", "BinaryWriter")),

        // 4.8 Serialization
        new("JsonSerializer", "4.8.3", Node: Name("JsonSerializer")),
        new("JsonSerializerOptions", "4.8.4", Node: Name("JsonSerializerOptions", "JsonNamingPolicy", "JsonStringEnumConverter")),
        new("JSON attributes", "4.8.5", Node: Attribute("JsonPropertyName", "JsonIgnore", "JsonRequired", "JsonInclude", "JsonConstructor")),
        new("attribute targets, such as [property: ...]", "4.8.5", Node: n => n.IsKind(SyntaxKind.AttributeTargetSpecifier)),
        new("polymorphic JSON", "4.8.7", Node: Attribute("JsonPolymorphic", "JsonDerivedType")),
        new("JSON converters", "4.8.8", Node: Name("JsonConverter")),
        new("JsonNode and JsonDocument", "4.8.9", Node: Name("JsonNode", "JsonObject", "JsonArray", "JsonDocument", "JsonElement")),
        new("XDocument and XElement", "4.8.10", Node: Name("XDocument", "XElement", "XAttribute")),

        // 5.1 Meet Unity: Sharpen Engine programs mention Sharpen.Engine, and use Unity's names.
        new("Debug.Log", "5.1.1", Node: Call("Debug", "Log")),
        new("MonoBehaviour", "5.1.6", Node: Name("MonoBehaviour")),
        new("GameObject", "5.1.6", Node: Name("GameObject")),
        new("AddComponent", "5.1.6", Node: Name("AddComponent")),
        new("Application.Run", "5.1.6", Node: Call("Application", "Run")),
        new("Debug.LogWarning and Debug.LogError", "5.1.7", Node: n => Call("Debug", "LogWarning")(n) || Call("Debug", "LogError")(n)),

        // 5.3 GameObjects and components
        new("Transform: parents and children", "5.3.3", Node: Name("SetParent", "GetChild", "childCount")),
        new("GetComponent", "5.3.5", Node: Name("GetComponent", "TryGetComponent", "GetComponents", "GetComponentInChildren", "GetComponentsInChildren", "GetComponentInParent")),
        new("[RequireComponent]", "5.3.6", Node: Attribute("RequireComponent")),
        new("SetActive", "5.3.7", Node: Name("SetActive", "activeSelf", "activeInHierarchy")),
        new("Destroy", "5.3.8", Node: Name("Destroy", "DestroyImmediate")),
        new("finding objects", "5.3.9", Node: n => Call("GameObject", "Find")(n)
            || Name("FindFirstObjectByType", "FindAnyObjectByType", "FindObjectsByType", "FindWithTag", "FindGameObjectsWithTag", "CompareTag")(n)),

        // 5.4 MonoBehaviour scripts
        new("Time", "5.4.4", Node: Static("Time", "deltaTime", "time", "unscaledTime", "unscaledDeltaTime", "timeScale", "fixedDeltaTime")),

        // 5.5 The Inspector and serialization
        new("[SerializeField]", "5.5.2", Node: Attribute("SerializeField")),
        new("[Serializable]", "5.5.3", Node: Attribute("Serializable", "NonSerialized")),
        new("Inspector attributes", "5.5.5", Node: Attribute("Header", "Tooltip", "Range", "Space", "TextArea", "HideInInspector")),

        // 5.6 Prefabs and scenes
        new("prefabs", "5.6.1", Node: Call("GameObject", "CreatePrefab")),
        new("Instantiate", "5.6.2", Node: Name("Instantiate")),
        new("SceneManager", "5.6.4", Node: Name("SceneManager")),
        new("DontDestroyOnLoad", "5.6.6", Node: Name("DontDestroyOnLoad")),

        // 5.7 ScriptableObjects
        new("ScriptableObject", "5.7.1", Node: Name("ScriptableObject")),
        new("[CreateAssetMenu]", "5.7.2", Node: Attribute("CreateAssetMenu")),
        new("JsonUtility", "5.7.6", Node: Name("JsonUtility")),

        // 5.8 Coroutines and timing
        new("StartCoroutine", "5.8.1", Node: Name("StartCoroutine")),
        new("WaitForSeconds and other waits", "5.8.2", Node: Name("WaitForSeconds", "WaitForSecondsRealtime", "WaitUntil", "WaitWhile", "WaitForEndOfFrame")),
        new("StopCoroutine", "5.8.3", Node: Name("StopCoroutine", "StopAllCoroutines")),

        // 5.9 Unity UI basics. Keys are read through the Input System, never the old Input class, which new Unity
        // projects refuse (it throws an InvalidOperationException).
        new("Canvas and TextMeshProUGUI", "5.9.1", Node: Name("Canvas", "TextMeshProUGUI")),
        new("Button and onClick", "5.9.3", Node: Name("Button", "onClick", "AddListener")),
        new("layout groups", "5.9.4", Node: Name("HorizontalLayoutGroup", "VerticalLayoutGroup")),
        new("ScrollRect", "5.9.5", Node: Name("ScrollRect")),
        new("TMP_InputField", "5.9.6", Node: Name("TMP_InputField")),
        new("Keyboard and the Input System", "5.9.8", Node: n => Name("Keyboard")(n) || Static("Input", "GetKeyDown", "anyKeyDown", "inputString")(n)),
        new("CanvasScaler", "5.9.9", Node: Name("CanvasScaler")),

        // 5.11 Testing in Unity
        new("NUnit: [Test] and Assert.That", "5.11.2", Node: n => Attribute("Test", "TestFixture")(n) || Call("Assert", "That")(n) || Static("Is", "EqualTo", "True", "False", "Null", "Not", "GreaterThan", "LessThan")(n)),
        new("[TestCase]", "5.11.3", Node: Attribute("TestCase")),
        new("[SetUp] and [TearDown]", "5.11.4", Node: Attribute("SetUp", "TearDown", "OneTimeSetUp", "OneTimeTearDown")),
        new("[UnityTest]", "5.11.6", Node: Attribute("UnityTest")),

        // 6.2 Randomness: Unity's Random (Sharpen Engine programs see it as Random; Unity's need UnityEngine.Random).
        new("UnityEngine.Random", "6.2.1", Node: Static("Random", "Range", "value", "InitState")),

        // 6.3 Game maths: Mathf.Clamp, Min and Max came in Part 5.
        new("Mathf's rounding", "6.3.1", Node: Static("Mathf", "RoundToInt", "FloorToInt", "CeilToInt", "Round", "Floor", "Ceil")),
        new("Vector2Int", "6.3.2", Node: Name("Vector2Int")),
        new("Mathf.Lerp and InverseLerp", "6.3.4", Node: Static("Mathf", "Lerp", "InverseLerp", "LerpUnclamped")),
        new("Mathf.SmoothStep", "6.3.5", Node: Static("Mathf", "SmoothStep")),
        new("Mathf.Clamp01, Repeat and PingPong", "6.3.7", Node: Static("Mathf", "Clamp01", "Repeat", "PingPong")),

        // 6.8 Data-driven design: Application.streamingAssetsPath came in lesson 5.7.6.
        new("Application.persistentDataPath", "6.8.9", Node: Static("Application", "persistentDataPath")),

        // Later Parts: none of these may appear before their lesson.
        new("async and await", "9.2.2", Node: n => n.IsKind(SyntaxKind.AwaitExpression)),
    ];

    /// <summary>The features a piece of code uses. It needn't compile: a fragment from a lesson's text works too.</summary>
    public static IReadOnlyList<CourseFeature> Used(string code)
    {
        var root = CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(LanguageVersion.Preview)).GetRoot();
        var nodes = root.DescendantNodesAndSelf().ToList();
        var trivia = root.DescendantTrivia(descendIntoTrivia: true).ToList();
        return Features
            .Where(f => (f.Node is { } node && nodes.Any(node)) || (f.Trivia is { } kind && trivia.Any(kind)))
            .ToList();
    }

    private static Func<SyntaxNode, bool> Kinds(params SyntaxKind[] kinds) => node => kinds.Any(node.IsKind);

    private static Func<SyntaxNode, bool> Keyword(SyntaxKind keyword) => node => node is PredefinedTypeSyntax type && type.Keyword.IsKind(keyword);

    private static Func<SyntaxNode, bool> Keywords(params SyntaxKind[] keywords) => node => keywords.Any(k => Keyword(k)(node));

    /// <summary>A call like Console.WriteLine(...): the type or variable before the dot, and the method after it (any, if null).</summary>
    private static Func<SyntaxNode, bool> Call(string target, string? method) => node =>
        node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access }
        && access.Expression.ToString() == target
        && (method is null || access.Name.Identifier.Text == method);

    /// <summary>A static member of a type, such as Time.deltaTime: the type's name, then the member after the dot.</summary>
    private static Func<SyntaxNode, bool> Static(string type, params string[] members) => node =>
        node is MemberAccessExpressionSyntax access
        && access.Expression.ToString() == type
        && members.Contains(access.Name.Identifier.Text);

    /// <summary>A member used after a dot, such as .Length, on anything but the Array class, whose methods are their own feature.</summary>
    private static Func<SyntaxNode, bool> Member(params string[] names) => node =>
        node is MemberAccessExpressionSyntax access
        && names.Contains(access.Name.Identifier.Text)
        && access.Expression.ToString() != "Array";

    private static Func<SyntaxNode, bool> Name(params string[] names) => node =>
        node is SimpleNameSyntax name && names.Contains(name.Identifier.Text);

    /// <summary>An attribute such as [Fact], written with or without its Attribute ending.</summary>
    private static Func<SyntaxNode, bool> Attribute(params string[] names) => node =>
        node is AttributeSyntax attribute
        && attribute.Name.ToString() is var name
        && names.Any(n => name == n || name == n + "Attribute");

    private static bool HasModifier(SyntaxTokenList modifiers, SyntaxKind kind) => modifiers.Any(m => m.IsKind(kind));

    private static bool IsLiteralOf<T>(SyntaxNode node) =>
        node is LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } literal && literal.Token.Value is T;

    private static bool IsText(ExpressionSyntax expression) =>
        expression.IsKind(SyntaxKind.StringLiteralExpression) || expression.IsKind(SyntaxKind.InterpolatedStringExpression);

    private static bool IsArithmetic(SyntaxNode node) => node switch
    {
        BinaryExpressionSyntax { RawKind: (int)SyntaxKind.AddExpression } add => !IsText(add.Left) && !IsText(add.Right),
        _ => node.IsKind(SyntaxKind.SubtractExpression) || node.IsKind(SyntaxKind.MultiplyExpression) || node.IsKind(SyntaxKind.DivideExpression),
    };

    /// <summary>What a break leaves: the nearest loop or switch section around it.</summary>
    private static SyntaxNode? Breaks(SyntaxNode node) =>
        node.Ancestors().FirstOrDefault(a => a is SwitchSectionSyntax or WhileStatementSyntax or DoStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax);

    /// <summary>A backslash in an ordinary string or char, where it starts an escape sequence; in verbatim and raw strings it doesn't.</summary>
    private static bool HasEscapeSequence(SyntaxNode node) => node switch
    {
        LiteralExpressionSyntax literal => (literal.Token.IsKind(SyntaxKind.StringLiteralToken) || literal.Token.IsKind(SyntaxKind.CharacterLiteralToken))
            && !literal.Token.Text.StartsWith('@') && literal.Token.Text.Contains('\\'),
        InterpolatedStringTextSyntax text => text.Parent is InterpolatedStringExpressionSyntax { StringStartToken.Text: "$\"" } && text.TextToken.Text.Contains('\\'),
        _ => false,
    };

    private static bool IsVerbatimOrRaw(SyntaxNode node) => node switch
    {
        LiteralExpressionSyntax literal => literal.Token.Text.StartsWith('@') || literal.Token.IsKind(SyntaxKind.SingleLineRawStringLiteralToken) || literal.Token.IsKind(SyntaxKind.MultiLineRawStringLiteralToken),
        InterpolatedStringExpressionSyntax interpolated => interpolated.StringStartToken.Text.Contains('@') || interpolated.StringStartToken.Text.Contains("\"\"\"", StringComparison.Ordinal),
        _ => false,
    };
}
