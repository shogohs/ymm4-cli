---
name: ymm4-install
description: Windows にゆっくりMovieMaker4（YMM4）用の ymm4cli とプラグインを導入・更新し、接続を確認する。初回セットアップや、CLI が見つからない、YMM4 に接続できないときに使う。
---

# YMM4-CLI の導入

Windows x64 で、YMM4 と同じ Windows ユーザーの PowerShell から作業する。

1. YMM4 4.58.0.0 が使えることを確認する。用意が必要なら [YMM4 の公式配布ページ](https://manjubox.net/ymm4/)と [対応バージョンの公式 Release](https://github.com/manju-summoner/YukkuriMovieMaker4/releases/tag/v4.58.0.0)を案内する。接続診断では、まず既存の CLI と YMM4 を確認する。
2. ユーザーが指定した配布 ZIP を使う。手元にない場合は [YMM4-CLI の GitHub Releases](https://github.com/shogohs/ymm4-cli/releases) から `ymm4-cli-vX.Y.Z-win-x64.zip` を取得する。バージョンの指定がなければ最新の公開 Release を使う。GitHub CLI があれば、指定バージョンの `gh release download` で取得できる。
3. ZIP を展開する。CLI の場所を指定されたらそこに `cli` フォルダーごと配置する。今後も同じ場所から使う場合は、特に指定がなければ `%LOCALAPPDATA%\Ymm4Cli\cli\ymm4cli.exe` になるよう配置する。更新時は同じ ZIP に入っている CLI とプラグインを使う。
4. `Ymm4Cli.Plugin.ymme` を開き、YMM4 のインストーラーに従う。インストーラーで操作が必要なら、利用者に該当の操作を案内する。開けない場合は YMM4 の「ヘルプ」→「YMM4用拡張子の関連付け」→「登録する」を確認する。インストール後に YMM4 を起動し、起動済みの場合は保存や作業中の編集に配慮して再起動する。
5. `ymm4cli.exe` の絶対パスを `$ymm4` に設定し、`& $ymm4 commands` で CLI の動作を確認する。続けて `& $ymm4 version` を実行し、終了コードと起動中の YMM4 のバージョンを確認する。接続できない場合は YMM4 の起動、プラグインの読み込み、実行ユーザー、YMM4 フォルダーの `user\log\` を確認する。作業結果として CLI の絶対パスと接続の成否を伝える。
