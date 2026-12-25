# 開発・公開メモ

公開作業をする人・AI向けのメモです。使い方は[使い方ガイド](usage.md)を参照してください。

## 新しい版の出し方

1. 変更したパッケージの `packages/<name>/package.json` の `version` を上げ、`CHANGELOG.md` に追記してcommit・pushします。
2. リポジトリの版タグ（例: `v2.16.0`）を作成してpushします。
3. GitHub Actions（`.github/workflows/publish.yml`）が全パッケージをZIP化し、`index.json` を更新します。
4. `Actions` タブでワークフローの成功を確認します。

## 注意

- 文書だけの変更では、版タグの作成やPublishワークフローの実行をしません。
- `index.json` はVCCが読み込むファイルです。削除や移動をしません。
- gitの作業フォルダとVCCのインストール先を兼用しません。VCCでInstallすると、フォルダの中身がZIPの内容で上書きされます。
- READMEには利用者向けの情報だけを載せます。ツールの使い方は `docs/usage.md`、開発者・AI向けの情報はこのファイルに書きます。
