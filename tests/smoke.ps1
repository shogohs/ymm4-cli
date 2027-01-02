param(
    [switch]$Live,
    [string]$CliPath = "$PSScriptRoot\..\src\Ymm4Cli\bin\Debug\net11.0-windows\ymm4cli.exe",
    [switch]$RequireReadyToRun
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$cli = $CliPath
$catalog = Get-Content "$PSScriptRoot\..\src\Commands-v4.58.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$list = & $cli commands
if ($LASTEXITCODE -ne 0 -or (Compare-Object $catalog.name ($list -replace '\s.*$',''))) {
    throw 'Command catalog mismatch'
}
if ($list -match 'DragCommandParameter|LayoutDocumentPane') { throw 'UI-only parameter listed' }

$seek = 'Seek  int | double | TimeSpan'
foreach ($expected in @(
    $seek
    'AddFileItem  AddFileItemCommandParameter | string | Collections.Generic.IEnumerable<string> | FileItemGroup.GroupedFile'
    'ScrollToFrame  TimeSpan | int'
)) {
    if ($list -cnotcontains $expected) { throw "Command signature mismatch: $expected" }
}

if ($RequireReadyToRun) {
    $assembly = [IO.Path]::ChangeExtension((Resolve-Path -LiteralPath $cli).Path, '.dll')
    dotnet run --file "$PSScriptRoot\VerifyReadyToRun.cs" -- $assembly
    if ($LASTEXITCODE -ne 0) { throw "ReadyToRun check failed: $assembly" }
}

function Assert-ExecError($Case, $Expected) {
    # Windows PowerShell treats redirected native stderr as a PowerShell error.
    $ErrorActionPreference = 'Continue'
    $arguments = $Case.Split(' ')
    $output = @(& $cli exec @arguments 2>&1)
    if ($LASTEXITCODE -eq 0 -or $output.Count -ne 1 -or [string]$output[0] -cne $Expected) {
        throw "Unexpected result for 'exec $Case' (exit ${LASTEXITCODE}): $output"
    }
}

if ($Live) {
    $version = @(& $cli version)
    if ($LASTEXITCODE -ne 0 -or $version.Count -ne 1 -or $version[0] -notmatch '^4\.[0-9]+\.[0-9]+(?:\.[0-9]+)?$') {
        throw "Version check failed (exit ${LASTEXITCODE}): $version"
    }
    Assert-ExecError 'UnknownCommand' '未知のコマンドです: UnknownCommand'
    foreach ($case in @('Seek', 'Seek bad', 'Seek --type int 1.5', 'Seek --type string 1')) {
        Assert-ExecError $case "引数が正しくありません: $seek"
    }
    Assert-ExecError 'SeekToStart extra' '引数が正しくありません: SeekToStart'
    & $cli exec Seek --type TimeSpan 00:00:00
    if ($LASTEXITCODE -ne 0) { throw 'TimeSpan seek failed' }
    $response = & $cli run Seek 1 | ConvertFrom-Json
    if ($LASTEXITCODE -ne 0) { throw 'Seek failed' }
    if ($response.result -ne 'OK' -or $null -eq $response.diff -or
        $response.diff.added.Count -ne 0 -or $response.diff.removed.Count -ne 0 -or $response.diff.changed.Count -ne 0) {
        throw 'Seeking should return an empty item diff'
    }
    $state = & $cli state | ConvertFrom-Json
    if ($LASTEXITCODE -ne 0 -or $state.currentFrame -ne 1 -or
        $state.items -isnot [array] -or $state.selectedItems -isnot [array]) {
        throw 'Unexpected state after seek'
    }
    & $cli exec SeekToStart
    if ($LASTEXITCODE -ne 0) { throw 'SeekToStart failed' }
    Assert-ExecError 'SeekToStart' 'SeekToStart は現在の状態では実行できません。'
}
