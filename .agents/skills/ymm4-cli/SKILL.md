---
name: ymm4-cli
description: 起動中のゆっくりMovieMaker4を ymm4cli から操作する。タイムラインの再生位置や選択アイテムの確認、素材の配置、YMM4 コマンドによる編集を行うときに使う。
---

# YMM4-CLI

## 接続とコマンドの特定

- Windows 上で、YMM4 プラグインが読み込まれた YMM4 と同じユーザーで CLI を実行する。CLI は、ユーザー指定のパス、PATH 上の `ymm4cli.exe`、`%LOCALAPPDATA%\Ymm4Cli\cli\ymm4cli.exe`、展開先の `cli\ymm4cli.exe` を確認する。開発リポジトリでは `src/Ymm4Cli/bin/Debug/net11.0-windows/ymm4cli.exe` も確認できる。PowerShell の例では、見つけた実行ファイルの絶対パスを `$ymm4` に設定する。
- `& $ymm4 version` で接続を確認する。CLI やプラグインが未導入の場合は `ymm4-install` の導入手順を使う。接続できない場合は YMM4 の起動とプラグインの読み込み、CLI を実行するユーザーを確認する。
- コマンド名や型が不明なら、起動前でも使える `& $ymm4 commands` の出力を絞る。たとえば `& $ymm4 commands | Select-String '^Seek(\s|$)'` で `Seek` の型を確認できる。`|` は型の選択肢、`-` または型の記載なしは引数なしを表す。複数の型に当てはまる値には `--type` を指定する。型の書式と JSON 出力の詳細は同梱の [コマンドリファレンス](references/COMMANDS.md) を読む。開発リポジトリで使う場合はリポジトリ直下の `COMMANDS.md` を参照する。

## 操作と結果の確認

1. 再生位置、選択、配置先に依存する操作の前には `state` を実行し、`currentFrame`、`items`、`selectedItems` から必要な情報を確認する。ファイルを渡すときは絶対パスを使う。
2. `run <名前> [引数...] [--type <型名>]` を実行する。連続する操作は順番に実行し、各操作の応答を確認してから次へ進む。
3. 終了コードを確認してから成功時の標準出力を JSON として読む。追加・削除・変更は `diff.added`、`diff.removed`、`diff.changed` で確認する。再生位置や選択を変更した場合は `state` を取り直す。これらの変更はアイテム差分に含まれない。

タイムラインが開いているときに、再生位置と選択だけを取り出す例。

```powershell
$output = & $ymm4 state
if ($LASTEXITCODE -ne 0) { throw 'YMM4 の状態を取得できませんでした。' }
$output | ConvertFrom-Json | Select-Object currentFrame, selectedItems
```

## 結果が確定しない場合

- `result` が `OK` で `diff` が `null` の場合は `reason` を確認する。`OutputVideo` などで実行を予約した場合は、YMM4 側で完了を確認するまで後続処理を進めない。
- 応答待ちのタイムアウトでは要求が適用済みの可能性がある。編集コマンドの自動再試行は避け、`state` や YMM4 の画面で適用結果を確認してから次の操作を決める。
