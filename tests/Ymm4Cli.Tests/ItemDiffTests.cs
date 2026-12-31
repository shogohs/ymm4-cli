using Xunit;

namespace Ymm4Cli.Tests;

public class ItemDiffTests
{
    static readonly ItemState Text = new("TextItem", 1, 120, 300, "元の文字");

    [Fact]
    public void EqualButDistinctKeysAreRemovalAndAddition()
    {
        var before = new ItemSnapshot([(new Key(1), Text)]);
        var after = new ItemSnapshot([(new Key(1), Text)]);

        var diff = before.CompareTo(after);

        Assert.Equal(Text, Assert.Single(diff.Removed));
        Assert.Equal(Text, Assert.Single(diff.Added));
        Assert.Empty(diff.Changed);
    }

    [Fact]
    public void ChangedItemKeepsBothValuesAndUnchangedItemsAreIgnored()
    {
        var key = new object();
        var other = new object();
        var edited = Text with { Layer = 2, Frame = 90, Length = 100, Text = "編集後" };
        var before = new ItemSnapshot([(key, Text), (other, Text)]);
        var after = new ItemSnapshot([(other, Text with { }), (key, edited)]);

        var diff = before.CompareTo(after);

        Assert.Empty(diff.Added);
        Assert.Empty(diff.Removed);
        var change = Assert.Single(diff.Changed);
        Assert.Equal(Text, change.Before);
        Assert.Equal(edited, change.After);
    }

    [Fact]
    public void SplitWithTwoNewReferencesRemovesOriginal()
    {
        var key = new object();
        var first = Text with { Length = 30 };
        var second = Text with { Frame = 150, Length = 270 };
        var before = new ItemSnapshot([(key, Text)]);
        var after = new ItemSnapshot([(new object(), first), (new object(), second)]);

        var diff = before.CompareTo(after);

        Assert.Empty(diff.Changed);
        Assert.Equal(new[] { first, second }, diff.Added);
        Assert.Equal(Text, Assert.Single(diff.Removed));
    }

    [Fact]
    public void TextOnlyEditIsAChange()
    {
        var key = new object();
        var before = new ItemSnapshot([(key, Text)]);
        var after = new ItemSnapshot([(key, Text with { Text = "" })]);

        var change = Assert.Single(before.CompareTo(after).Changed);
        Assert.Equal("元の文字", change.Before.Text);
        Assert.Equal("", change.After.Text);
    }

    [Fact]
    public void ReorderingItemsDoesNotReportEdits()
    {
        var a = new object();
        var b = new object();
        var shape = new ItemState("ShapeItem", 0, 0, 100);
        var before = new ItemSnapshot([(a, Text), (b, shape)]);
        var after = new ItemSnapshot([(b, shape), (a, Text)]);

        var diff = before.CompareTo(after);

        Assert.Empty(diff.Added);
        Assert.Empty(diff.Removed);
        Assert.Empty(diff.Changed);
    }

    record Key(int Id);
}
