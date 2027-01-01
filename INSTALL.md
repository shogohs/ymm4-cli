# 導入手順

## 必要なもの

- Windows
- [ゆっくりMovieMaker4 4.58.0.0](https://manjubox.net/ymm4/release/4.58.0.0/)
- ビルド用の .NET SDK 11
- このリポジトリのソースコード

YMM4 内で動くプラグインと、PowerShell から実行する CLI の両方を用意します。

## ビルドとプラグインの配置

YMM4 を終了し、PowerShell でリポジトリのルートを開きます。[設定ファイルのサンプル](Directory.Build.local.props.sample)をコピーします。

```powershell
Copy-Item .\Directory.Build.local.props.sample .\Directory.Build.local.props
```

`Directory.Build.local.props` を開き、`YMM4DirPath` に `YukkuriMovieMaker.dll` と `YukkuriMovieMaker.Plugin.dll` があるフォルダーの絶対パスを設定します。
環境変数 `YMM4DirPath` に値がある場合はそちらが優先され、設定ファイルは省略できます。

```powershell
dotnet build
$ymm4 = (Resolve-Path '.\src\Ymm4Cli\bin\Debug\net11.0-windows\ymm4.exe').Path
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

[README の使用例](README.md#はじめて使う) · [コマンドリファレンス](COMMANDS.md) · [開発者向け情報](DEVELOPERS.md)
