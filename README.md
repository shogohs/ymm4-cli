# YMM4-CLI

起動中のゆっくりMovieMaker4 を、同じ Windows ユーザーの CLI から操作します。対象は YMM4 4.58.0 です。

## 導入

ビルドと導入の手順は [README.development.md](README.development.md) を参照してください。

## 使い方

- `ymm4 version` は起動中の YMM4 のバージョンを表示します。
- `ymm4 state` は現在のタイムラインの再生位置、全アイテム、選択中のアイテムを JSON で表示します。
- `ymm4 commands` は [225 件のコマンド](src/Commands-v4.58.json) と CLI で指定できる引数の型を表示します。YMM4 の起動は不要です。型の記載がない行と `-` は引数なし、`|` は型の選択肢を表します。
- `ymm4 run <名前> [引数...] [--type <型名>]` はメインウィンドウでコマンドを実行し、アイテムの差分を JSON で表示します。従来の `ymm4 exec` も同じ動作です。名前の大文字と小文字は区別しません。型は一覧の順に判定します。型を指定する場合は `--type` を使います。

```powershell
& $ymm4 commands | Select-String Seek
& $ymm4 exec Seek --type TimeSpan 00:00:02.500
& $ymm4 exec AddTextItem 120 2
$image = (Resolve-Path '.\背景.png').Path
& $ymm4 exec AddFileItem $image
& $ymm4 exec AddFileItem --type AddFileItemCommandParameter 120 2 ImageItem $image
```

| 型 | 指定方法 |
| --- | --- |
| `int`, `double`, `bool`, `TimeSpan`, `Guid` | 整数、小数（小数点は `.`）、`true` / `false`、時刻、GUID |
| `string`, `Uri` | 文字列または絶対 URI。ファイルは YMM4 側で解決するため絶対パスを推奨 |
| `string[]`, `Collections.Generic.IEnumerable<string>` | パスを空白区切りで列挙 |
| `Point` | X Y |
| `AddItemCommandParameter` | フレーム レイヤー |
| `AddFileItemCommandParameter` | `--type` を指定し、フレーム レイヤー ファイル種別 パス（複数可） |
| `FileItemGroup.GroupedFile` | 履歴のパス、またはファイル種別とパス。複数パスと区別するには `--type` を指定 |
| `RecentFile` | プロジェクト履歴のパス |
| `DockingLayoutPreset`, `OpenToolWindowCommandArgs` | 保存済みレイアウト名、ツールプラグイン名 |
| `ControlPointVisibility`, `AreaLayoutPresets`, `ThumbnailExtension` | 列挙値の名前。例は `OnSelected`、`RightItemBottomTimeline`、`Png` |

ドラッグ中の情報とドッキングペインは YMM4 の UI 内のオブジェクトなので、引数の候補から除外しています。

## 状態と差分

`ymm4 run AddTextItem` を空のタイムラインで実行した例です。

```json
{
  "result": "OK",
  "diff": {
    "added": [{"type":"TextItem","layer":0,"frame":0,"length":300,"text":""}],
    "removed": [],
    "changed": []
  }
}
```

続けて `ymm4 state` を実行すると、追加したテキストが選択されていることも確認できます。

```json
{
  "currentFrame": 0,
  "items": [{"type":"TextItem","layer":0,"frame":0,"length":300,"text":""}],
  "selectedItems": [{"type":"TextItem","layer":0,"frame":0,"length":300,"text":""}]
}
```

`frame` は開始フレーム、`length` はフレーム数です。`text` はテキストの本文またはボイスのセリフで、それ以外の型では省略します。

- `added` は追加後、`removed` は削除前のアイテムです。同じオブジェクトの項目が変わった場合は、`changed` に `before` と `after` のペアが入ります。分割で元のオブジェクトが置き換わると、削除 1 件と追加 2 件になります。
- 差分の対象は上記のアイテム項目だけです。シークや選択だけが変わった場合は 3 配列とも空になります。操作後の再生位置や選択は `state` で確認してください。
- `OutputVideo` や `CloseProject` など時間がかかるコマンドでは、実行を予約した時点で `{"result":"OK","diff":null,"reason":"…"}` を返します。書き出しやダイアログ操作の完了は示しません。タイムラインを取得できない場合や実行中に切り替わった場合も、`diff` は `null` になり、`reason` に理由が入ります。

## エラーとタイムアウト

引数が不正な場合や、先頭での `SeekToStart` など現在の状態で実行できない場合は、標準エラーに理由を出し、終了コード 1 を返します。
接続できない場合は YMM4 の `user\log\` を確認してください。

CLI は YMM4 への接続を最長3秒、要求の送信後は応答を最長10秒待ちます。
応答がタイムアウトした場合は、標準エラーに「実行結果不明」と表示して終了コード 1 を返します。YMM4 側で処理が続いている可能性があり、CLI は自動再試行しません。
