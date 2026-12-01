namespace Sharpen.Core.Projects;

/// <summary>A starting point for a new project.</summary>
public sealed record ProjectTemplate(string Key, string Title, string Description, IReadOnlyList<CodeFile> Files);

/// <summary>The templates offered when creating a project.</summary>
public static class ProjectTemplates
{
    public const string ConsoleApp = "console";
    public const string ClassLibrary = "library";
    public const string CrmStarter = "crm";
    public const string Scratchpad = "scratchpad";

    public static IReadOnlyList<ProjectTemplate> All { get; } =
    [
        new(ConsoleApp, "Console app", "A program that talks to you through text.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    // Your program starts here.
                    Console.WriteLine("What's your name?");
                    var name = Console.ReadLine();
                    Console.WriteLine($"Hello, {name}!");

                    """,
            },
        ]),
        new(ClassLibrary, "Class library", "Reusable classes, with a Program.cs to try them out.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    using Library;

                    var calculator = new Calculator();
                    Console.WriteLine(calculator.Add(2, 3));

                    """,
            },
            new CodeFile
            {
                Name = "Calculator.cs",
                Text = """
                    namespace Library;

                    public class Calculator
                    {
                        public int Add(int a, int b) => a + b;
                    }

                    """,
            },
        ]),
        new(CrmStarter, "CRM starter", "The first pieces of PocketCRM: customers and a sales pipeline.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    using PocketCrm.Models;

                    var ada = new Customer { Name = "Ada Lovelace", Email = "ada@example.com" };
                    ada.Advance();

                    Console.WriteLine($"{ada.Name} is now at the {ada.Stage} stage.");

                    """,
            },
            new CodeFile
            {
                Name = "Models/Customer.cs",
                Text = """
                    namespace PocketCrm.Models;

                    // A person or company you sell to.
                    public class Customer
                    {
                        public int Id { get; init; }
                        public required string Name { get; set; }
                        public string? Email { get; set; }
                        public Stage Stage { get; private set; } = Stage.Lead;

                        public void Advance()
                        {
                            Stage = Stage switch
                            {
                                Stage.Lead => Stage.Prospect,
                                Stage.Prospect => Stage.Won,
                                _ => Stage,
                            };
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Models/Stage.cs",
                Text = """
                    namespace PocketCrm.Models;

                    public enum Stage
                    {
                        Lead,
                        Prospect,
                        Won,
                        Lost,
                    }

                    """,
            },
        ]),
        new(Scratchpad, "Scratchpad", "One file for quick experiments.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    // Try anything here. Tap Run to see what happens.
                    Console.WriteLine(2 + 2);

                    """,
            },
        ]),
    ];

    public static ProjectTemplate Get(string key) =>
        All.FirstOrDefault(t => t.Key == key)
        ?? throw new ArgumentException($"Unknown template '{key}'.", nameof(key));

    /// <summary>Creates a new project from a template, with fresh copies of its files.</summary>
    public static CodeProject Create(string templateKey, string name)
    {
        var template = Get(templateKey);
        return new CodeProject
        {
            Id = CodeProject.NewId(),
            Name = name,
            Template = template.Key,
            Files = template.Files.Select(f => new CodeFile { Name = f.Name, Text = f.Text }).ToList(),
        };
    }
}
