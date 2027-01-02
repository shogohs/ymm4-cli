# 開発者向け情報

## 導入

[ソースからの導入手順](INSTALL.md#ソースからビルドする)に沿ってビルドし、プラグインの接続を確認してください。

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
./tests/smoke.ps1 -CliPath "$PWD/obj/publish/ymm4cli.exe" -RequireReadyToRun
```

## 配布とリリース

[Package and release](.github/workflows/release.yml) は Windows x64 runner で、同じコミットから CLI とプラグインを Release ビルドします。[global.json](global.json) の .NET SDK と [YMM4 4.58.0.0 Lite の公式 ZIP](https://github.com/manju-summoner/YukkuriMovieMaker4/releases/tag/v4.58.0.0) を使います。ZIP は SHA-256 を照合し、ビルド用の DLL 2 本を一時フォルダーへ取り出します。

配布 ZIP には .NET ランタイムとライセンスを含む `cli/` と、ルートにプラグイン DLL を格納した `Ymm4Cli.Plugin.ymme` が入ります。公開前に展開して CLI のコマンド一覧、ReadyToRun、両方のビルドのバージョンと ZIP の中身を検査します。 [.ymme の公式パッケージ化手順](https://manjubox.net/ymm4/faq/plugin/how_to_make/#プラグインの配布用パッケージ化)

利用者向けの `INSTALL.md` と `.agents/skills/` の `ymm4-install`、`ymm4-cli`、`ymm4-uninstall` も同梱します。配布用の `skills/ymm4-cli/references/COMMANDS.md` はリポジトリ直下の `COMMANDS.md` からコピーします。

### 公開せずに検証する

配布ワークフローの手動実行と再実行は、リポジトリオーナーのアカウントで行います。

ワークフローが既定ブランチに入った後、`gh workflow run release.yml --ref main` で手動実行できます。成功した実行から `gh run download <run-id> --name ymm4-cli-win-x64` でプレビュー ZIP を取得できます。

ローカルで同じ ZIP を確認するには、Windows x64、PowerShell 7.4 以降、[global.json](global.json) の .NET SDK、GitHub CLI を用意してリポジトリのルートで実行します。

```powershell
New-Item -ItemType Directory -Force obj | Out-Null
$ymm4Zip = 'obj/YukkuriMovieMaker_v4.58.0.0_Lite.zip'
gh release download v4.58.0.0 --repo manju-summoner/YukkuriMovieMaker4 `
  --pattern 'YukkuriMovieMaker_v4.58.0.0_Lite.zip' --output $ymm4Zip --skip-existing
./scripts/package-release.ps1 -Ymm4ZipPath $ymm4Zip -Version 0.0.0-preview
```

`obj/release/ymm4-cli-v0.0.0-preview-win-x64.zip` ができます。実機では [リリース版の導入手順](INSTALL.md#リリース版を使う)で `.ymme` をインストールし、`& $ymm4 version` で接続を確認します。

### GitHub Releases に公開する

プレビューを確認したコミットに、未使用の `vX.Y.Z` 形式のタグを付けて push します。タグの数字に先頭ゼロは使いません。GitHub Actions が有効で、公開ジョブに `contents: write` が許可されていることが前提です。

リリースタグはリポジトリオーナーのアカウントで push します。GitHub のタグルールセットで `v[0-9]*` の作成・更新・削除を制限し、オーナーだけを例外に設定します。 [GitHub のタグルール](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets)

```powershell
git tag -a v1.2.3 -m 'v1.2.3'
git push origin refs/tags/v1.2.3
```

ワークフローが成功すると、タグと同名の GitHub Release に `ymm4-cli-v1.2.3-win-x64.zip` が添付されます。
