using System.Windows.Threading;
using YukkuriMovieMaker.Commons;

namespace Ymm4Cli;

internal sealed class RequestHandler(Dispatcher dispatcher)
{
    public async Task<Response> RunAsync(Request request)
    {
        if (request.Command is null)
            return new(AppVersion.Current.ToString());

        var window = TimelineReader.MainWindow();
        const string unavailable = "現在のタイムラインを取得できません。";
        if (request.Command == Request.StateCommand)
        {
            var timeline = TimelineReader.GetTimeline(window);
            return timeline is null ? new(Error: unavailable) : new("OK", State: TimelineReader.State(timeline));
        }

        if (!CommandCatalog.All.TryGetValue(request.Command, out var spec))
            throw new ArgumentException($"未知のコマンドです: {request.Command}");

        var execute = CommandBinder.Bind(request, spec, window);
        if (spec.Name is "OutputVideo" or "OutputExo" or "OpenProject" or "CloseProject" or "CreateProject"
            or "SaveProject" or "SaveProjectAs" or "OpenScenarioFile" or "ImportSubtitleFile"
            or "ImportSubtitleFileAsVoiceItem" or "ExportCharacters" or "ExportLogFile" or "Exit" or "CloseWindow")
        {
            _ = dispatcher.InvokeAsync(execute);
            return new("OK", Reason: "長時間の処理やダイアログを伴うため、実行を予約し、完了を待たずに返しました。");
        }

        var current = TimelineReader.GetTimeline(window);
        var before = current is null ? null : TimelineReader.Snapshot(current);
        execute();
        await dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);

        var after = TimelineReader.GetTimeline(window);
        if (before is null || after is null)
            return new("OK", Reason: unavailable);
        if (!ReferenceEquals(current, after))
            return new("OK", Reason: "実行中にタイムラインが切り替わりました。");
        return new("OK", Diff: before.CompareTo(TimelineReader.Snapshot(after)));
    }
}
