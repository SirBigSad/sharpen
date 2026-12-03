using Sharpen.Core.Projects;

namespace Sharpen.Core.Tests;

/// <summary>Data files: JSON checked and tidied, and JSON and CSV edited as tables.</summary>
public class DataFileTests
{
    private const string Items = """
        [
          { "name": "Sword", "damage": 7, "magic": false },
          { "name": "Bow", "damage": 5, "range": 30 }
        ]
        """;

    [Fact]
    public void A_json_list_of_records_edits_as_a_table_and_keeps_its_kinds_of_value()
    {
        var table = DataTable.Open("Data/items.json", Items, out var whyNot);

        Assert.Null(whyNot);
        Assert.NotNull(table);
        Assert.Equal(["name", "damage", "magic", "range"], table.Columns);
        Assert.Equal(CellKind.Missing, table[1, 2].Kind);

        Assert.Equal("damage needs a number, like 12 or 2.5.", table.Set(1, 1, "six"));
        Assert.Null(table.Set(1, 1, "6"));
        Assert.Null(table.Set(0, 2, "TRUE"));
        table.AddRow();
        Assert.Null(table.Set(2, 0, "Axe"));
        Assert.Null(table.Set(2, 3, "12"));

        Assert.Equal("""
            [
              {
                "name": "Sword",
                "damage": 7,
                "magic": true
              },
              {
                "name": "Bow",
                "damage": 6,
                "range": 30
              },
              {
                "name": "Axe",
                "range": 12
              }
            ]
            """, table.Write());
    }

    [Fact]
    public void Says_why_json_with_lists_inside_cannot_be_a_table()
    {
        Assert.Null(DataTable.Open("items.json", """[{ "name": "Sword", "tags": ["sharp"] }]""", out var whyNot));
        Assert.Contains("tags holds a list", whyNot, StringComparison.Ordinal);
    }

    [Fact]
    public void A_csv_file_edits_as_a_table_with_quotes_kept_where_needed()
    {
        var table = DataTable.Open("prices.csv", "name,price\nSword,10\n\"Potion, small\",2\n", out _);

        Assert.NotNull(table);
        Assert.Equal("Potion, small", table[1, 0].Value);
        Assert.Null(table.Set(0, 1, "12"));
        Assert.Equal("name,price\nSword,12\n\"Potion, small\",2\n", table.Write());
    }

    [Fact]
    public void Json_problems_say_where_they_are()
    {
        var problem = Assert.Single(JsonFiles.Check(new Dictionary<string, string>
        {
            ["Data/hero.json"] = "{\n  \"hp\": 10,\n}",
            ["Data/ok.json"] = "{ \"hp\": 10 }",
            ["notes.txt"] = "{ not json",
        }));

        Assert.Equal((JsonFiles.ProblemId, "Data/hero.json", 3), (problem.Id, problem.FileName, problem.Line));
        Assert.StartsWith("This isn't valid JSON", problem.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tidy_lays_json_out_and_keeps_letters_as_they_are()
    {
        Assert.Equal("[\n  {\n    \"name\": \"Épée\",\n    \"damage\": 7\n  }\n]\n", JsonFiles.Tidy("[{\"name\":\"Épée\",\"damage\":7}]\n"));
        Assert.Null(JsonFiles.Tidy("{ \"hp\": "));
    }
}
