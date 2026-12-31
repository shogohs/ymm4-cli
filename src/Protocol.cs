using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ymm4Cli;

internal record Request(string? Command, string[] Arguments, string? Type = null)
{
    public const string PipeName = "ymm4-cli";
    public const string StateCommand = "state";
}

internal record Response(string? Result = null, string? Error = null,
    TimelineState? State = null, ItemDiff? Diff = null, string? Reason = null);

internal record CommandSpec(string Name, string?[] Parameters)
{
    public static readonly Dictionary<string, CommandSpec> All = Load();

    static Dictionary<string, CommandSpec> Load()
    {
        using var json = typeof(CommandSpec).Assembly.GetManifestResourceStream("commands.json")!;
        var specs = JsonSerializer.Deserialize(json, CatalogJson.Default.CommandSpecArray)!;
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

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(CommandSpec[]))]
internal partial class CatalogJson : JsonSerializerContext;
