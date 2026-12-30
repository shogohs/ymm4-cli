# ymm4-cli

起動中の YMM4 を、CLI からネームドパイプ経由で操作する。

## 制約

- コードは極めてシンプル・コンパクトに保つ。方向はユーザーが示す。
- ポートは開けない。パイプのアクセス権は現在のユーザーのみ。

## 環境

- .NET SDK 11
- YMM4 のフォルダは環境変数 `YMM4DirPath` または Git 管理外の `Directory.Build.local.props` で指定する
- プラグイン配置先: `$(YMM4DirPath)\user\plugin\Ymm4Cli.Plugin\`
- プラグイン DLL を差し替えたら YMM4 を再起動する
- 失敗時は `$(YMM4DirPath)\user\log\` を見る

## ビルド

```
dotnet build
```

プラグインのビルドで YMM4 のプラグインフォルダへコピーする。CLI は `ymm4 version`。
