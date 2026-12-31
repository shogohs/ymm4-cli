using System.Text.Json.Serialization;

namespace Ymm4Cli;

internal record ItemState(string Type, int Layer, int Frame, int Length,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Text = null);

internal record TimelineState(int CurrentFrame, ItemState[] Items, ItemState[] SelectedItems);
internal record ItemChange(ItemState Before, ItemState After);
internal record ItemDiff(ItemState[] Added, ItemState[] Removed, ItemChange[] Changed);

internal sealed class ItemSnapshot(IEnumerable<(object Key, ItemState Value)> items)
{
    readonly Dictionary<object, ItemState> values =
        items.ToDictionary(i => i.Key, i => i.Value, ReferenceEqualityComparer.Instance);

    public ItemDiff CompareTo(ItemSnapshot after)
    {
        List<ItemState> added = [], removed = [];
        List<ItemChange> changed = [];
        foreach (var (key, current) in after.values)
        {
            if (!values.TryGetValue(key, out var previous))
                added.Add(current);
            else if (previous != current)
                changed.Add(new(previous, current));
        }
        foreach (var (key, previous) in values)
            if (!after.values.ContainsKey(key))
                removed.Add(previous);

        return new(added.ToArray(), removed.ToArray(), changed.ToArray());
    }
}
