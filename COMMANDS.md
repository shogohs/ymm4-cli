# コマンドリファレンス

以下の PowerShell 例では、`ymm4cli.exe` の絶対パスを設定した `$ymm4` を使います。

| コマンド | 動作 |
| --- | --- |
| `ymm4cli version` | 起動中の YMM4 のバージョンを表示します。引数なしで `ymm4cli` を実行した場合も同じです。 |
| `ymm4cli state` | 現在のタイムラインの再生位置、全アイテム、選択中のアイテムを JSON で表示します。 |
| `ymm4cli commands` | コマンド名と引数の型を表示します。YMM4 の起動は不要です。 |
| `ymm4cli run <名前> [引数...] [--type <型名>]` | YMM4 のメインウィンドウでコマンドを実行し、アイテムの差分を JSON で表示します。`exec` も同じ動作です。 |

## コマンドを探す

`commands` には YMM4 4.58 のコマンドカタログにある 225 件が表示されます。型が付いていない行と `-` は引数なし、`|` は型の選択肢を表します。ドラッグ中の情報とドッキングペインを渡す型は、YMM4 の UI 内部で使うため選択肢から除外しています。実行可否は編集中の状態や選択内容によって変わります。

```powershell
& $ymm4 commands | Select-String '^Seek(\s|$)'
```

## 引数を渡す

コマンド名と `--type` で指定する型名は大文字・小文字を区別しません。型を省略すると、一覧の順に引数の個数や形式を照合します。候補が複数ある場合や型を固定したい場合は `--type` を指定します。

```powershell
& $ymm4 run Seek --type TimeSpan 00:00:02.500
& $ymm4 run AddTextItem 120 2
$image = (Resolve-Path '.\背景.png').Path
& $ymm4 run AddFileItem $image
& $ymm4 run AddFileItem --type AddFileItemCommandParameter 120 2 ImageItem $image
```

ファイルパスは YMM4 側で扱うため、絶対パスを推奨します。空白を含むパスを直接書くときは引用符で囲みます。

| 型 | 指定方法 |
| --- | --- |
| `int`, `double`, `bool`, `TimeSpan`, `Guid` | 整数、小数（小数点は `.`）、`true` / `false`、時刻（例 `00:00:02.500`）、GUID |
| `string`, `Uri` | 文字列、絶対 URI |
| `string[]`, `Collections.Generic.IEnumerable<string>` | パスを 1 件以上、空白区切りで指定 |
| `Point` | X 座標、Y 座標の順 |
| `AddItemCommandParameter` | 開始フレーム、レイヤーの順 |
| `AddFileItemCommandParameter` | `--type` を指定し、開始フレーム、レイヤー、ファイル種別、パス（複数可）の順 |
| `FileItemGroup.GroupedFile` | 履歴のパス、またはファイル種別とパス。`AddFileItem` では他の型もパスを受け取るため `--type` で指定 |
| `RecentFile` | プロジェクト履歴のパス |
| `DockingLayoutPreset`, `OpenToolWindowCommandArgs` | 保存済みレイアウト名、ツールプラグイン名 |
| `ControlPointVisibility`, `AreaLayoutPresets`, `ThumbnailExtension` | 列挙値の名前（例 `OnSelected`、`RightItemBottomTimeline`、`Png`） |

## 状態と差分

空のタイムラインで `ymm4cli run AddTextItem` を実行した場合の出力例です。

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

続けて `ymm4cli state` を実行すると、再生位置（`currentFrame`）と、追加したテキストアイテムが選択中であることを確認できます。

```json
{
  "currentFrame": 0,
  "items": [{"type":"TextItem","layer":0,"frame":0,"length":300,"text":""}],
  "selectedItems": [{"type":"TextItem","layer":0,"frame":0,"length":300,"text":""}]
}
```

`frame` は開始フレーム、`length` はアイテムの長さをフレーム数で表します。`text` はテキストの本文またはボイスのセリフです。この項目はテキストアイテムとボイスアイテムに含まれます。

- `added` は追加後、`removed` は削除前のアイテムです。同じアイテムの項目が変わると `changed` に `before` と `after` が入ります。分割で元のアイテムが置き換わると、削除 1 件と追加 2 件として表示されます。
- 差分の対象は、例に示したアイテムの項目に限られます。再生位置や選択だけが変わった場合は 3 配列とも空です。操作後の再生位置や選択は `state` で確認できます。
- `OutputVideo` や `CloseProject` などは、実行を予約した時点で `{"result":"OK","diff":null,"reason":"…"}` を返します。書き出しやダイアログ操作の完了は YMM4 側で確認してください。タイムラインを取得できない場合や実行中に切り替わった場合も `diff` は `null` になり、`reason` に理由が入ります。

## エラーとタイムアウト

未知のコマンド、型に合わない引数、現在の状態では実行できない操作などでは、標準エラーに理由を出力し、終了コード 1 を返します。

CLI は YMM4 への接続を最長 3 秒、要求を送信してから応答を最長 10 秒待ちます。接続できない場合は、YMM4 の起動、プラグインの読み込み、CLI と YMM4 を同じ Windows ユーザーで実行しているかを確認してください。

応答がタイムアウトすると、標準エラーに「実行結果不明」と表示して終了コード 1 を返します。YMM4 側で処理が続いている可能性があるため、自動再試行は行いません。
