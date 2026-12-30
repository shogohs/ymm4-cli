using System.Text.Json;

namespace Ymm4Cli;

internal record Request(string? Command, string[] Arguments, string? Type = null)
{
    public const string PipeName = "ymm4-cli";
}

internal record Response(string? Result = null, string? Error = null);

internal record CommandSpec(string Name, string?[] Parameters)
{
    public static readonly Dictionary<string, CommandSpec> All = Load();

    static Dictionary<string, CommandSpec> Load()
    {
        using var json = typeof(CommandSpec).Assembly.GetManifestResourceStream("commands.json")!;
        var specs = JsonSerializer.Deserialize<CommandSpec[]>(json, JsonSerializerOptions.Web)!;
        return specs.Select(s => s with
        {
            Parameters = s.Parameters.Where(p => p is not
                ("YukkuriMovieMaker.Views.Behaviors.DragBehavior.DragCommandParameter" or
                 "AvalonDock.Layout.LayoutDocumentPane")).ToArray()
        }).ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
    }

    public override string ToString() =>
        Parameters is [null] ? Name : $"{Name}  {string.Join(" | ", Parameters.Select(p => p ?? "-"))}";
}
