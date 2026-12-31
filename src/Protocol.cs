namespace Ymm4Cli;

internal record Request(string? Command, string[] Arguments, string? Type = null)
{
    public const string PipeName = "ymm4-cli";
    public const string StateCommand = "state";
}

internal record Response(string? Result = null, string? Error = null,
    TimelineState? State = null, ItemDiff? Diff = null, string? Reason = null);
