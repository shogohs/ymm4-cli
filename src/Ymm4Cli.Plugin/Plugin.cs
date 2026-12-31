using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using YukkuriMovieMaker.Plugin;

namespace Ymm4Cli;

public sealed class Plugin : IPlugin
{
    public string Name => "YMM4 CLI";

    readonly Dispatcher dispatcher = Application.Current.Dispatcher;
    readonly RequestHandler requestHandler;

    public Plugin()
    {
        requestHandler = new(dispatcher);
        _ = Task.Run(ServeAsync);
    }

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
            return await dispatcher.InvokeAsync(() => requestHandler.RunAsync(request)).Task.Unwrap();
        }
        catch (Exception ex)
        {
            return new(Error: ex.Message);
        }
    }
}
