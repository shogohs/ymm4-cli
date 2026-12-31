using System.Text.Json.Serialization;

namespace Ymm4Cli;

internal record ItemState(string Type, int Layer, int Frame, int Length,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Text = null);

internal record TimelineState(int CurrentFrame, ItemState[] Items, ItemState[] SelectedItems);
internal record ItemChange(ItemState Before, ItemState After);
internal record ItemDiff(ItemState[] Added, ItemState[] Removed, ItemChange[] Changed);
