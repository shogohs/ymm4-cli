using System.CommandLine;
using System.IO.Pipes;
using System.Text.Json;
using Ymm4Cli;

var version = new Command("version", "起動中の YMM4 のバージョンを表示");
version.SetAction(_ => SendAsync(new Request(null, [])));

var commands = new Command("commands", "コマンドと引数の型を一覧表示（- は引数なし）");
commands.SetAction(_ =>
{
    foreach (var spec in CommandSpec.All.Values)
        Console.WriteLine(spec);
});

var name = new Argument<string>("name");
var values = new Argument<string[]>("args") { Arity = ArgumentArity.ZeroOrMore };
var type = new Option<string>("--type") { Description = "引数の型を明示（省略時は自動判定）" };
var exec = new Command("exec", "YMM4 のコマンドを実行（例: ymm4 exec Seek 120）") { name, values, type };
exec.SetAction(async result =>
{
    var command = result.GetRequiredValue(name);
    if (!CommandSpec.All.ContainsKey(command))
    {
        Console.Error.WriteLine($"未知のコマンドです: {command}");
        return 1;
    }
    return await SendAsync(new Request(command, result.GetValue(values) ?? [], result.GetValue(type)));
});

var root = new RootCommand("起動中の YMM4 を操作します。") { version, commands, exec };
return await root.Parse(args.Length == 0 ? ["version"] : args).InvokeAsync();

static async Task<int> SendAsync(Request request)
{
    try
    {
        using var pipe = new NamedPipeClientStream(".", Request.PipeName, PipeDirection.InOut,
            PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        await pipe.ConnectAsync(3000);
        using var writer = new StreamWriter(pipe, leaveOpen: true) { AutoFlush = true };
        using var reader = new StreamReader(pipe, leaveOpen: true);
        writer.WriteLine(JsonSerializer.Serialize(request));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var line = await reader.ReadLineAsync(deadline.Token);
        var response = JsonSerializer.Deserialize<Response>(line ?? throw new EndOfStreamException());
        if (response?.Result is not null)
        {
            Console.WriteLine(response.Result);
            return 0;
        }
        Console.Error.WriteLine(response?.Error ?? "YMM4 からの応答が不正です。");
    }
    catch (TimeoutException)
    {
        Console.Error.WriteLine("YMM4 に接続できません。起動とプラグインの配置を確認してください。");
    }
    catch (OperationCanceledException)
    {
        Console.Error.WriteLine("YMM4 の応答がタイムアウトしました。実行結果不明です。");
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex.Message);
    }
    return 1;
}
