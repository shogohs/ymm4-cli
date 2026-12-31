using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Plugin;

namespace Ymm4Cli;

public sealed class Plugin : IPlugin
{
    public string Name => "YMM4 CLI";

    readonly Dispatcher dispatcher = Application.Current.Dispatcher;

    public Plugin() => _ = Task.Run(ServeAsync);

    async Task ServeAsync()
    {
        while (true)
        {
            try
            {
                await using var pipe = new NamedPipeServerStream(
                    Request.PipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await pipe.WaitForConnectionAsync();
                using var reader = new StreamReader(pipe, leaveOpen: true);
                string? line;
                using (var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(3)))
                    line = await reader.ReadLineAsync(deadline.Token);
                if (line is null || !pipe.IsConnected)
                    continue;

                await using var writer = new StreamWriter(pipe, leaveOpen: true);
                await writer.WriteLineAsync(JsonSerializer.Serialize(await HandleAsync(line)));
            }
            catch (OperationCanceledException)
            {
                // The client did not send a complete request in time.
            }
            catch (IOException)
            {
                await Task.Delay(100);
            }
        }
    }

    async Task<Response> HandleAsync(string line)
    {
        try
        {
            var request = JsonSerializer.Deserialize<Request>(line) ?? throw new JsonException();
            return await dispatcher.InvokeAsync(() => RunAsync(request)).Task.Unwrap();
        }
        catch (Exception ex)
        {
            return new(Error: ex.Message);
        }
    }

    async Task<Response> RunAsync(Request request)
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

        var execute = CommandRunner.Prepare(request, window);
        var name = CommandSpec.All[request.Command].Name;
        if (name is "OutputVideo" or "OutputExo" or "OpenProject" or "CloseProject" or "CreateProject"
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
