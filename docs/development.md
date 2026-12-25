# 開発・公開メモ

開発や公開作業をする人・AI向けのメモです。使い方は[使い方ガイド](usage.md)を参照してください。

## 守ること

- パッケージID、アセットの `.meta`（GUID）、メニュー名を安易に変えません。利用者のプロジェクトの参照や手順が壊れます。
- 無料 / 🔒FANBOX限定の区分を勝手に変えません。
- パスワードなどの秘密情報を、コード、文書、ログ、コミットに書きません。
- 有償アセットや第三者のコード・素材を同梱しません。
- 公開済みの版は中身を変えません。直すときは必ず版を上げます。
- push、版タグの作成、公開は、管理者の承認を得てから行います。

## このメモの更新

- 作業を始める前にこのメモを読み、終わったら内容が今の実装と合っているか確認します。
- 公開方法、依存関係、認証の扱いが変わったときや、新しくつまずいた点が見つかったときは、同じ作業の中で更新します。
- 古くなった記述は残さず直します。推測は書かず、確認できたことだけを書きます。

## どこに何があるか

| 場所 | 内容 |
|---|---|
| `README.md` | 利用者向けの一覧と導入方法だけ |
| `docs/usage.md` | 全ツールの使い方 |
| `docs/development.md` | このメモ。READMEからはリンクしない |
| `packages/<name>/` | 各パッケージの本体。`package.json` の版が正 |
| `Releases/` | 配布中のZIP。過去の版も消さない |
| `index.json` | VCCが読み込む一覧。削除・移動しない |
| `CHANGELOG.md` | 更新履歴 |

## 依存関係の書き方

- 共通認証は `"com.menoustore.license": ">=1.0.0 <2.0.0"` のように範囲で指定します。`"1.0.0"` と書くと完全固定になり、認証を更新した利用者に競合の警告が出ます（2026-12-26に修正）。
- ほかの依存も、特別な理由がなければ範囲で指定します。

## 🔒ツールの認証

- `MenouStore.License.LicenseAuth` を使います。ツールごとに別の認証を作りません。
- メニューを開く処理と `OnGUI` の両方で `IsAuthenticated` を確認し、未認証なら `OpenAuthWindow` を呼びます。Productは全ツール共通の `default` です。
- 認証済みの利用者が再認証を求められないように、Productの名前は変えません。

## 新しい版の出し方

共通の準備:

1. 最新の `origin/master` から作業を始めます。
2. `packages/<name>/package.json` の `version` を上げ、`CHANGELOG.md` に追記します。
3. 画面や手順が変わったら `docs/usage.md` も直します。ツールを追加したら、READMEの一覧にも1行足します。

### 方法A: 版タグで公開（全パッケージ）

1. masterへpushし、リポジトリの版タグ（例: `v2.16.0`）を作成してpushします。
2. GitHub Actions（`.github/workflows/publish.yml`）がZIPと `index.json` を更新し、masterへ自動でcommitします。成功を確認したら、手元にも取り込みます。

**変更していないパッケージのZIPも作り直されます。** 同じ版でもZIPのハッシュが変わるので、一部のツールだけを直すときは方法Bを使います。

### 方法B: 変更したパッケージだけ公開

1. パッケージの中身をZIPにし、`Releases/<name>-<version>.zip` に置きます。`package.json` がZIPの直下に来るようにします。
2. ZIPのSHA-256を計算し、`.github/scripts/update_index.py` で `index.json` に追加します。

```bash
python .github/scripts/update_index.py packages/<name>/package.json <name> <version> <sha256> \
  https://raw.githubusercontent.com/menou2846/com.menoustore.menotool/master/Releases/<name>-<version>.zip menou2846/com.menoustore.menotool
```

3. ZIP、`index.json`、`package.json`、`CHANGELOG.md` を同じcommitにしてmasterへpushします。版タグは付けません。

## 公開前後の確認

- Unity 2022.3で、コンパイルエラーがないこととメニューが開くことを確認します。できなかった確認は「未検証」と書きます。
- 公開後、`index.json` の `zipSHA256` と、ダウンロードしたZIPのSHA-256が一致することを確認します。
- 公開直後は、GitHubの配信キャッシュで古い `index.json` が返ることがあります。数分待ってから確認します。
- 文書だけの変更では、版を上げず、版タグもPublishワークフローも使いません。

## 過去につまずいた点

- **`Assembly with name '...' already exists`:** 同じツールが `Assets` とVCC（`Packages`）の両方に入っています。片方だけ残します。Assets側を外すときは、Scene / Prefabからの参照を確認し、`.meta` と一緒に `Assets` の外へ退避します。両者でGUIDが違うと、参照が切れることがあります。
- **`vrc-get` での導入テスト:** Windowsでは環境変数 `LOCALAPPDATA` を差し替えても隔離されず、実際のVCC / ALCOMの設定に書き込まれます。テスト用リポジトリを追加したら、終わったあとに `vrc-get repo remove <id>` で外します。
- **VCCのインストール先での開発:** VCCで更新すると、フォルダの中身がZIPの内容で上書きされます。開発は必ずgitの作業フォルダで行います。
- **Unityのログ:** 複数のUnityを同時に開くと、同じ `Editor.log` に混ざることがあります。どのプロジェクトの出力かを確認します。

## このリポジトリ固有の注意

- Particle Live ManagerはTimelineの内部機能を使っているため、Timelineを更新したら再確認が必要です。旧Assets版と同時には導入できません。
- Hierarchy Visualizerの折りたたみは、Unityの内部機能を使っています。Unityの版を変えたら再確認が必要です。
- Hierarchy Visualizerはワールドでも使えるように、`com.vrchat.avatars` ではなく `com.vrchat.base` に依存しています。
- Color Variant ApplierはTargetのプレハブを上書き保存します。動作確認にはコピーしたプレハブを使います。
