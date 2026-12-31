using System.IO.Pipes;
using System.Text.Json;

namespace Ymm4Cli;

internal static class PipeClient
{
    public static async Task<Response> SendAsync(Request request)
    {
        using var pipe = new NamedPipeClientStream(".", Request.PipeName, PipeDirection.InOut,
            PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        await pipe.ConnectAsync(3000);
        using var writer = new StreamWriter(pipe, leaveOpen: true) { AutoFlush = true };
        using var reader = new StreamReader(pipe, leaveOpen: true);
        writer.WriteLine(JsonSerializer.Serialize(request, CliJson.Default.Request));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var line = await reader.ReadLineAsync(deadline.Token);
        return JsonSerializer.Deserialize(line ?? throw new EndOfStreamException(), CliJson.Default.Response)
            ?? new Response();
    }
}
