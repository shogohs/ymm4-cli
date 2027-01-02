param(
    [Parameter(Mandatory)]
    [string]$ZipPath,
    [Parameter(Mandatory)]
    [string]$Version
)

$ErrorActionPreference = 'Stop'
$documents = [ordered]@{
    'INSTALL.md' = 'INSTALL.md'
    'skills/ymm4-install/SKILL.md' = '.agents/skills/ymm4-install/SKILL.md'
    'skills/ymm4-cli/SKILL.md' = '.agents/skills/ymm4-cli/SKILL.md'
    'skills/ymm4-uninstall/SKILL.md' = '.agents/skills/ymm4-uninstall/SKILL.md'
    'skills/ymm4-cli/references/COMMANDS.md' = 'COMMANDS.md'
}
$ZipPath = (Resolve-Path -LiteralPath $ZipPath).Path
$zip = [IO.Compression.ZipFile]::OpenRead($ZipPath)
try {
    $files = @($zip.Entries | Where-Object Name | ForEach-Object FullName)
    $requiredFiles = @(
        'Ymm4Cli.Plugin.ymme'
        'cli/ymm4cli.exe'
        'cli/ymm4cli.dll'
        'cli/ymm4cli.deps.json'
        'cli/ymm4cli.runtimeconfig.json'
        'cli/coreclr.dll'
        'cli/hostfxr.dll'
        'cli/hostpolicy.dll'
        'cli/LICENSE.TXT'
        'cli/THIRD-PARTY-NOTICES.TXT'
    ) + @($documents.Keys)
    foreach ($required in $requiredFiles) {
        if ($files -cnotcontains $required) { throw "Missing release file: $required" }
    }
    $unexpected = $files | Where-Object {
        ($_ -cne 'Ymm4Cli.Plugin.ymme' -and $_ -cnotlike 'cli/*' -and $_ -cnotin $documents.Keys) -or
        [IO.Path]::GetFileName($_) -match '^(YukkuriMovieMaker|Ymm4Cli\.Plugin\.dll$|ymm4\.exe$)'
    }
    if ($unexpected) { throw "Unexpected release files: $unexpected" }
}
finally {
    $zip.Dispose()
}

$temp = [IO.Directory]::CreateTempSubdirectory('ymm4-cli-test-')
try {
    [IO.Compression.ZipFile]::ExtractToDirectory($ZipPath, $temp.FullName)
    foreach ($document in $documents.GetEnumerator()) {
        $source = Join-Path "$PSScriptRoot/.." $document.Value
        $packaged = Join-Path $temp.FullName $document.Key
        if ((Get-FileHash -LiteralPath $source).Hash -ne (Get-FileHash -LiteralPath $packaged).Hash) {
            throw "Release file differs from source: $($document.Key)"
        }
    }

    $package = [IO.Compression.ZipFile]::OpenRead((Join-Path $temp.FullName 'Ymm4Cli.Plugin.ymme'))
    try {
        if ($package.Entries.Count -ne 1 -or $package.Entries[0].FullName -cne 'Ymm4Cli.Plugin.dll') {
            throw 'The .ymme must contain only Ymm4Cli.Plugin.dll at its root.'
        }
        $pluginDll = Join-Path $temp.FullName 'Ymm4Cli.Plugin.dll'
        [IO.Compression.ZipFileExtensions]::ExtractToFile($package.Entries[0], $pluginDll)
    }
    finally {
        $package.Dispose()
    }

    $cliDir = Join-Path $temp.FullName 'cli'
    $runtime = (Get-Content (Join-Path $cliDir 'ymm4cli.runtimeconfig.json') -Raw | ConvertFrom-Json).runtimeOptions
    $deps = Get-Content (Join-Path $cliDir 'ymm4cli.deps.json') -Raw | ConvertFrom-Json
    if ($runtime.includedFrameworks.name -notcontains 'Microsoft.NETCore.App' -or
        $runtime.framework -or $runtime.frameworks -or $deps.runtimeTarget.name -notlike '*/win-x64') {
        throw 'The CLI must be published self-contained for win-x64.'
    }
    foreach ($dll in @((Join-Path $cliDir 'ymm4cli.dll'), $pluginDll)) {
        if (([Diagnostics.FileVersionInfo]::GetVersionInfo($dll).ProductVersion -split '\+', 2)[0] -cne $Version) {
            throw "Unexpected product version: $dll"
        }
    }
    & "$PSScriptRoot/smoke.ps1" -CliPath (Join-Path $cliDir 'ymm4cli.exe') -RequireReadyToRun
}
finally {
    $temp.Delete($true)
}
