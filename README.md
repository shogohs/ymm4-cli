# YMM4-CLI

ゆっくりMovieMaker4（YMM4）を PowerShell やスクリプトから操作するツールです。
タイムラインの確認、再生位置の移動、素材の追加などを自動化できます。

## はじめて使う

1. [導入手順](INSTALL.md)に沿って CLI と YMM4 プラグインを用意します。
2. CLI と同じ Windows ユーザーで YMM4 を起動し、タイムラインを開きます。
3. 導入時に `$ymm4` を設定した PowerShell で試します。

```powershell
& $ymm4 version
& $ymm4 state
```

`version` は起動中の YMM4 のバージョンを表示します。
`state` は現在の再生位置、アイテム一覧、選択中のアイテムを JSON で表示します。

タイムラインを編集する例として、変更してよいプロジェクトでテキストアイテムを追加できます。追加結果は JSON の差分で確認できます。

```powershell
& $ymm4 run AddTextItem
```

[コマンドリファレンス](COMMANDS.md)に、コマンドの探し方、引数、JSON 出力、エラー時の挙動をまとめています。

AI エージェントから使う場合は、配布 ZIP に同梱した導入・操作・アンインストール用のスキルを登録できます。 [AI エージェントで使う](INSTALL.md#ai-エージェントで使う)
