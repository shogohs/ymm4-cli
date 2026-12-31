using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ymm4Cli;

internal record CommandSpec(string Name, string?[] Parameters)
{
    public override string ToString() =>
        Parameters is [null] ? Name : $"{Name}  {string.Join(" | ", Parameters.Select(p => p ?? "-"))}";
}

internal static class CommandCatalog
{
    public static readonly Dictionary<string, CommandSpec> All = Load();

    static Dictionary<string, CommandSpec> Load()
    {
        using var json = typeof(CommandCatalog).Assembly.GetManifestResourceStream("commands.json")!;
        var specs = JsonSerializer.Deserialize(json, CatalogJson.Default.CommandSpecArray)!;
        return specs.Select(s => s with
        {
            Parameters = s.Parameters.Where(p => p is not
                ("YukkuriMovieMaker.Views.Behaviors.DragBehavior.DragCommandParameter" or
                 "AvalonDock.Layout.LayoutDocumentPane")).ToArray()
        }).ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(CommandSpec[]))]
internal partial class CatalogJson : JsonSerializerContext;
