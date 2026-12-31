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

## タイムラインの取得

ツールパネルを開かずに CLI だけで使えるように、UI スレッドで `Application.Current.Windows` から `MainViewModel` を持つウィンドウを探します。YMM4 4.58.0 では `MainViewModel` が internal、`TimelineViewModel.timeline` が非公開のため、[TimelineReader.cs](src/Ymm4Cli.Plugin/TimelineReader.cs) で `ActiveTimelineViewModel` と `timeline` をリフレクションで読みます。取得後は公開型の `Timeline` と `IItem` を使います。

通常のコマンドは実行前と UI の `ApplicationIdle` 到達後に値をコピーし、オブジェクト参照で照合します。パイプの応答は既存の `Result` と `Error` を維持し、`State`、`Diff`、`Reason` を追加しています。

## 動作確認

`dotnet test tests/Ymm4Cli.Tests` で YMM4 をインストールせずに差分計算をテストできます。

`tests\smoke.ps1` は一覧を検証します。
`-Live` を付けると起動中の YMM4 でバージョン、引数エラー、シーク後の差分と状態を確認し、再生位置を先頭に戻します。

`dotnet publish` で Release と RID を指定した場合に ReadyToRun を有効にします。発行版の一覧と ReadyToRun を確認する手順です。

```powershell
dotnet publish src/Ymm4Cli/Ymm4Cli.csproj -c Release -r win-x64 --self-contained false -o obj/publish
./tests/smoke.ps1 -CliPath "$PWD/obj/publish/ymm4.exe" -RequireReadyToRun
```
