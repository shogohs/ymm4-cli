# 開発者向け情報

## 導入

- Windows で .NET SDK 11 を用意します。
- `~/Directory.Build.local.props.sample`をコピーして、リポジトリのルートに `Directory.Build.local.props` を作成し、`YukkuriMovieMaker.Plugin.dll` があるフォルダの絶対パスを指定します。

環境変数 `YMM4DirPath` を設定した場合はそちらが優先され、設定ファイルは不要です。
YMM4 を終了してから、リポジトリのルートで実行します。

```powershell
dotnet build
$ymm4 = '.\src\Ymm4Cli\bin\Debug\net11.0-windows\ymm4.exe'
& $ymm4 commands
```

ビルド時に DLL が YMM4 の `user\plugin\Ymm4Cli.Plugin\` にコピーされます。
YMM4 を起動して、同じ PowerShell で動作を確認します。DLL を更新したら YMM4 を再起動してください。

```powershell
& $ymm4 version
& $ymm4 exec Seek 120
& $ymm4 exec SeekToStart
```

プラグインは接続後3秒以内に要求行の改行を受信できなければ、その接続を閉じて次の接続を待ちます。

## 動作確認

`tests\smoke.ps1` は一覧を検証します。
`-Live` を付けると起動中の YMM4 でバージョン、引数エラー、シークを確認し、再生位置を先頭に戻します。
