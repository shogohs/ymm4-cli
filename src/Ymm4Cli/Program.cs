using System.CommandLine;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Ymm4Cli;

var version = new Command("version", "起動中の YMM4 のバージョンを表示");
version.SetAction(_ => SendAndPrintAsync(new Request(null, [])));

var state = new Command("state", "現在のタイムライン、再生位置、選択中のアイテムを JSON で表示");
state.SetAction(_ => SendAndPrintAsync(new Request(Request.StateCommand, [])));

var commands = new Command("commands", "コマンドと引数の型を一覧表示（- は引数なし）");
commands.SetAction(_ =>
{
    foreach (var spec in CommandCatalog.All.Values)
        Console.WriteLine(spec);
});

var name = new Argument<string>("name");
var values = new Argument<string[]>("args") { Arity = ArgumentArity.ZeroOrMore };
var type = new Option<string>("--type") { Description = "引数の型を明示（省略時は自動判定）" };
var exec = new Command("run", "YMM4 のコマンドを実行し、アイテムの差分を JSON で表示") { name, values, type };
exec.Aliases.Add("exec");
exec.SetAction(async result =>
{
    var command = result.GetRequiredValue(name);
    if (!CommandCatalog.All.ContainsKey(command))
    {
        Console.Error.WriteLine($"未知のコマンドです: {command}");
        return 1;
    }
    return await SendAndPrintAsync(new Request(command, result.GetValue(values) ?? [], result.GetValue(type)));
});

var root = new RootCommand("起動中の YMM4 を操作します。") { version, state, commands, exec };
return await root.Parse(args.Length == 0 ? ["version"] : args).InvokeAsync();

static async Task<int> SendAndPrintAsync(Request request)
{
    try
    {
        var response = await PipeClient.SendAsync(request);
        if (response.Result is not null)
        {
            var json = new CliJson(new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            });
            Console.WriteLine(response switch
            {
                { State: not null } => JsonSerializer.Serialize(response.State, json.TimelineState),
                { Diff: not null } or { Reason: not null } => JsonSerializer.Serialize(
                    new RunResult(response.Result, response.Diff, response.Reason), json.RunResult),
                _ => response.Result
            });
            return 0;
        }
        Console.Error.WriteLine(response.Error ?? "YMM4 からの応答が不正です。");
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

internal record RunResult(string Result, ItemDiff? Diff,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Reason);

[JsonSerializable(typeof(Request))]
[JsonSerializable(typeof(Response))]
[JsonSerializable(typeof(RunResult))]
internal partial class CliJson : JsonSerializerContext;
