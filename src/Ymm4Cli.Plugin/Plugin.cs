using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Plugin;

namespace Ymm4Cli;

public sealed class Plugin : IPlugin
{
    public string Name => "YMM4 CLI";

    public Plugin() => _ = Task.Run(ServeAsync);

    static async Task ServeAsync()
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

    static async Task<Response> HandleAsync(string line)
    {
        try
        {
            var request = JsonSerializer.Deserialize<Request>(line) ?? throw new JsonException();
            if (request.Command is null)
                return new(AppVersion.Current.ToString());

            var app = Application.Current;
            await app.Dispatcher.InvokeAsync(() => CommandRunner.Execute(request, app.MainWindow));
            return new("OK");
        }
        catch (Exception ex)
        {
            return new(Error: ex.Message);
        }
    }
}
