param(
    [Parameter(Mandatory)]
    [string]$Ymm4ZipPath,
    [Parameter(Mandatory)]
    [ValidatePattern('^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-preview)?$')]
    [string]$Version
)

$ErrorActionPreference = 'Stop'
$sourceZip = (Resolve-Path -LiteralPath $Ymm4ZipPath).Path
$expectedHash = '88cd71150463233e58a20ddffb5af815449fc7b52839a7cc6c9813551fd031ca'
if ((Get-FileHash -LiteralPath $sourceZip -Algorithm SHA256).Hash -ne $expectedHash) {
    throw 'SHA-256 mismatch for the official YMM4 4.58.0.0 Lite ZIP.'
}

$temp = [IO.Directory]::CreateTempSubdirectory('ymm4-cli-release-')
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $references = (New-Item -ItemType Directory -Path (Join-Path $temp.FullName 'references')).FullName
    $zip = [IO.Compression.ZipFile]::OpenRead($sourceZip)
    try {
        foreach ($name in @('YukkuriMovieMaker.dll', 'YukkuriMovieMaker.Plugin.dll')) {
            $entry = $zip.GetEntry($name)
            if ($null -eq $entry) { throw "Missing YMM4 reference: $name" }
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $references $name))
        }
    }
    finally {
        $zip.Dispose()
    }

    $artifacts = Join-Path $temp.FullName 'build'
    $bundle = (New-Item -ItemType Directory -Path (Join-Path $temp.FullName 'bundle')).FullName
    $cli = Join-Path $bundle 'cli'
    dotnet publish src/Ymm4Cli/Ymm4Cli.csproj -c Release -r win-x64 --self-contained true `
        --artifacts-path $artifacts -o $cli "-p:Version=$Version" -p:DebugType=none
    if ($LASTEXITCODE -ne 0) { throw 'CLI publish failed.' }

    $plugin = Join-Path $temp.FullName 'plugin'
    dotnet build src/Ymm4Cli.Plugin/Ymm4Cli.Plugin.csproj -c Release --artifacts-path $artifacts `
        -o $plugin "-p:YMM4DirPath=$references" "-p:Version=$Version" -p:DeployYmm4Plugin=false -p:DebugType=none
    if ($LASTEXITCODE -ne 0) { throw 'Plugin build failed.' }

    $package = [IO.Compression.ZipFile]::Open((Join-Path $bundle 'Ymm4Cli.Plugin.ymme'), 'Create')
    try {
        $pluginDll = 'Ymm4Cli.Plugin.dll'
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($package, (Join-Path $plugin $pluginDll), $pluginDll) | Out-Null
    }
    finally {
        $package.Dispose()
    }

    Copy-Item -LiteralPath 'INSTALL.md' -Destination $bundle
    $skills = (New-Item -ItemType Directory -Path (Join-Path $bundle 'skills')).FullName
    Copy-Item -LiteralPath '.agents/skills/ymm4-install', '.agents/skills/ymm4-cli', '.agents/skills/ymm4-uninstall' `
        -Destination $skills -Recurse
    $cliReferences = (New-Item -ItemType Directory -Force -Path (Join-Path $skills 'ymm4-cli/references')).FullName
    Copy-Item -LiteralPath 'COMMANDS.md' -Destination $cliReferences

    $zipName = "ymm4-cli-v$Version-win-x64.zip"
    $zipPath = Join-Path $temp.FullName $zipName
    [IO.Compression.ZipFile]::CreateFromDirectory($bundle, $zipPath)
    & ./tests/release.ps1 -ZipPath $zipPath -Version $Version

    $output = (New-Item -ItemType Directory -Force -Path 'obj/release').FullName
    Move-Item -LiteralPath $zipPath -Destination (Join-Path $output $zipName) -Force
    Write-Output (Join-Path $output $zipName)
}
finally {
    Pop-Location
    $temp.Delete($true)
}
