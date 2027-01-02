---
name: ymm4-uninstall
description: Windows で YMM4-CLI の ymm4cli.exe と Ymm4Cli.Plugin をアンインストールする。CLI やプラグインの片方だけを削除する場合や、登録した YMM4-CLI 用スキルも整理する場合に使う。
---

# YMM4-CLI のアンインストール

YMM4 と同じ Windows ユーザーの PowerShell で作業する。

1. 依頼に沿って削除対象を決める。通常のアンインストールは CLI とプラグインが対象。AI スキルと PATH の変更は、利用者がその整理も依頼したときに扱う。
2. CLI は利用者が指定した場所、`%LOCALAPPDATA%\Ymm4Cli\cli\ymm4cli.exe`、`Get-Command ymm4cli.exe -All`、展開済みフォルダーにある `cli\ymm4cli.exe` を手掛かりに探す。プラグインは利用中の YMM4 フォルダーの `user\plugin` 配下にある `Ymm4Cli.Plugin.dll` を確認する。開発ビルドの既定の配置先は `user\plugin\Ymm4Cli.Plugin\Ymm4Cli.Plugin.dll`。複数のインストールがあり対象を特定できない場合は、候補の絶対パスを示して利用者に確認する。 [YMM4 のプラグイン配置先](https://manjubox.net/ymm4/faq/plugin/how_to_use/)
3. プラグインを削除する前に、編集中のプロジェクトを保存できる状態で YMM4 を通常の手順で終了する。削除するファイルやフォルダーの実パスを確認し、PowerShell を使う場合は `-LiteralPath` で指定する。
   - プラグインは確認した `Ymm4Cli.Plugin.dll` を削除する。専用フォルダーが空になった場合は、そのフォルダーも削除できる。
   - CLI は配布物専用であることを中身と実パスから確認できた `cli` フォルダーを削除する。共有フォルダーに展開していた場合は、対応する配布 ZIP と照合できたファイルだけを対象にする。範囲を確定できない場合は、削除前に利用者に確認する。
   - YMM4 本体、`user` フォルダー、プロジェクト、素材、設定、他のプラグインは保持する。
4. 削除したパスを `Test-Path -LiteralPath` で確認する。別の CLI が PATH 上で見つかる場合はそのパスを報告する。YMM4 を起動できる場合は、設定のプラグイン一覧から該当のプラグインが消えたことを確認する。
5. PATH の整理を依頼されていれば、この CLI 専用であると確認できた項目だけを外す。スキルの削除も依頼されていれば、登録先を確認し、対象の `ymm4-install`、`ymm4-cli`、`ymm4-uninstall` フォルダーを最後に削除する。削除した対象と未確認の項目を伝える。
