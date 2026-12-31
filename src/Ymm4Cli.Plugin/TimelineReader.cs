using System.Reflection;
using System.Windows;
using YukkuriMovieMaker.Project;
using YukkuriMovieMaker.Project.Items;
using YukkuriMovieMaker.ViewModels;

namespace Ymm4Cli;

internal static class TimelineReader
{
    public static Window MainWindow()
    {
        var app = Application.Current;
        return app.Windows.OfType<Window>()
            .Where(w => w.DataContext?.GetType().FullName == "YukkuriMovieMaker.ViewModels.MainViewModel")
            .OrderByDescending(w => w.IsActive)
            .ThenByDescending(w => w == app.MainWindow)
            .FirstOrDefault() ?? throw new InvalidOperationException("YMM4 のメインウィンドウが見つかりません。");
    }

    // YMM4 4.58: MainViewModel は internal、TimelineViewModel.timeline は非公開。
    public static Timeline? GetTimeline(Window window)
    {
        var context = window.DataContext;
        var viewModel = context?.GetType().GetProperty("ActiveTimelineViewModel")?.GetValue(context);
        if (viewModel is not TimelineViewModel)
            return null;

        return typeof(TimelineViewModel).GetField("timeline", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.GetValue(viewModel) as Timeline;
    }

    public static TimelineState State(Timeline timeline) => new(timeline.CurrentFrame,
        timeline.Items.Select(Read).ToArray(), timeline.SelectedItems.Select(Read).ToArray());

    public static ItemSnapshot Snapshot(Timeline timeline) =>
        new(timeline.Items.Select(item => ((object)item, Read(item))));

    static ItemState Read(IItem item) =>
        new(item.GetType().Name, item.Layer, item.Frame, item.Length, item switch
        {
            TextItem text => text.Text,
            VoiceItem voice => voice.Serif,
            _ => null
        });
}
