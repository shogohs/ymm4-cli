# 導入手順

## リリース版を使う

Windows x64 と [ゆっくりMovieMaker4 4.58.0.0](https://manjubox.net/ymm4/release/4.58.0.0/) が必要です。CLI は .NET ランタイムを同梱しています。

1. [GitHub Releases](https://github.com/shogohs/ymm4-cli/releases) から `ymm4-cli-vX.Y.Z-win-x64.zip` を取得し、展開します。
2. `Ymm4Cli.Plugin.ymme` をダブルクリックし、YMM4 のインストーラーの指示に従います。起動しない場合は、YMM4 の「ヘルプ」→「YMM4用拡張子の関連付け」→「登録する」を選びます。
3. ZIP を展開したフォルダーで PowerShell を開き、CLI のパスを設定します。移動する場合は `cli` フォルダーごと移動してください。

```powershell
$ymm4 = (Resolve-Path '.\cli\ymm4cli.exe').Path
& $ymm4 commands
```

[接続の確認](#接続の確認)に進みます。

## AI エージェントで使う

配布 ZIP を展開し、`skills/` 内の `ymm4-install`、`ymm4-cli`、`ymm4-uninstall` をフォルダーごと、利用する AI のスキル置き場にコピーします。Codex ではプロジェクトの `.agents/skills/` に置きます。どのプロジェクトでも使う場合は `~/.agents/skills/` に置きます。

AI が YMM4 と同じ Windows ユーザーで PowerShell を実行できる環境で使います。CLI を `%LOCALAPPDATA%\Ymm4Cli\cli\ymm4cli.exe` に置くと、スキルがその場所を探せます。別の場所に置いた場合は、CLI の絶対パスを AI に伝えてください。

- 初回や更新時は「`$ymm4-install` で CLI とプラグインの導入・接続を確認して」と依頼します。
- 接続できたら「`$ymm4-cli` で選択中のアイテムを確認して」など、YMM4 で行いたい操作を依頼します。
- 削除するときは「`$ymm4-uninstall` で CLI とプラグインをアンインストールして」と依頼します。スキルも削除する場合は、その旨を伝えます。

## ソースからビルドする

- Windows
- [ゆっくりMovieMaker4 4.58.0.0](https://manjubox.net/ymm4/release/4.58.0.0/)
- リポジトリの `global.json` で指定する .NET SDK 11.0.101（同じ SDK 機能帯の新しいパッチも可）
- このリポジトリのソースコード

YMM4 内で動くプラグインと、PowerShell から実行する CLI の両方を用意します。

YMM4 を終了し、PowerShell でリポジトリのルートを開きます。設定ファイルのサンプルをコピーします。

```powershell
Copy-Item .\Directory.Build.local.props.sample .\Directory.Build.local.props
```

`Directory.Build.local.props` を開き、`YMM4DirPath` に `YukkuriMovieMaker.dll` と `YukkuriMovieMaker.Plugin.dll` があるフォルダーの絶対パスを設定します。
環境変数 `YMM4DirPath` に値がある場合はそちらが優先され、設定ファイルは省略できます。

```powershell
dotnet build
$ymm4 = (Resolve-Path '.\src\Ymm4Cli\bin\Debug\net11.0-windows\ymm4cli.exe').Path
& $ymm4 commands
```

ビルド時に `Ymm4Cli.Plugin.dll` が YMM4 の `user\plugin\Ymm4Cli.Plugin\` に配置されます。`commands` は YMM4 を起動する前でも実行できます。

## 接続の確認

YMM4 を起動し、同じ Windows ユーザーの PowerShell で実行します。

```powershell
& $ymm4 version
```

起動中の YMM4 のバージョンが表示されれば接続できています。CLI の場所は PowerShell セッションごとに `$ymm4` に設定してください。プラグインを更新したときは YMM4 を再起動します。

接続できない場合は、YMM4 の起動とプラグインの配置先を確認し、YMM4 フォルダーの `user\log\` を確認してください。

コマンドリファレンスは配布 ZIP の `skills/ymm4-cli/references/COMMANDS.md` か、リポジトリ直下の `COMMANDS.md` を参照してください。
