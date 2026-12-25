# menotool (Public)

menou-store が公開しているVRChatアバター制作用のEditor拡張ツール集です。今後Public化するツールもここに追加していきます。Privateとは異なり、GitHubアカウント不要で誰でもインストールできます。

## 含まれるパッケージ

**インストールできること**と**実際に機能が使えること**は別です。🔒が付いているパッケージは、VCCでインストールしても、購入時に配布されるパスワードで認証するまではツールの本体機能が動きません(メニューを実行すると認証ウィンドウが開くだけの状態になります)。

| | VCCでの表示名 | 内容 |
|---|---|---|
| 🔓 無料 | **Hierarchy Visualizer** | VRChatアバター/ワールドのヒエラルキー構造を可視化するEditor拡張(ワールドプロジェクトでも導入可)。Hierarchyをまとめて折りたたむ/展開する機能も同梱 |
| 🔓 無料 | **Object Name Cleanup** | オブジェクト名の一括クリーンアップ |
| 🔓 無料 | **Armature Path Checker** | 2つのプレハブのアーマチュア構造を比較し、指定したボーン名のパス一致をチェックするEditor拡張 |
| 🔓 無料 | **Thumbnail Capture** | Post Processing Stack v2対応のサムネイル撮影Editor拡張(VRChat SDK不要、`com.unity.postprocessing`が必要) |
| 🔓 無料 | **Prefab Grid Placer** | 選択したプレハブをグリッド配置するEditor拡張 |
| 🔒 **Fanbox限定(要パスワード認証)** | **Color Variant Applier** | ソースプレハブのマテリアルをターゲットプレハブへパスマッチングで一括コピーする、色違い(カラバリ)量産向けEditor拡張 |
| 🔒 **Fanbox限定(要パスワード認証)** | **PhysBone Auto Binder** | 衣装のPhysBoneのrootTransformと、VRC Constraintのソース(1個前提)を、名前でアバター本体のボーンに自動マッチングして一括設定するEditor拡張 |
| 🔒 **Fanbox限定(要パスワード認証)** | **Folder GUID Duplicator** | フォルダ(Prefab / Animator / Material / Texture / FBXなど)を丸ごと新しいGUIDで複製し、フォルダ内どうしの参照を複製側へ付け替えるEditor拡張。フォルダ外への参照・効いていないPrefab上書き・未使用アセットの確認と修正、Animator付きPrefab単体の複製モードも搭載 |
| 🔓 無料 | **Particle Live Manager** | アバターのパーティクルライブ制作を支援するEditor拡張。項目別のRecorded編集、Timeline音源プレビュー、Modular Avatar用FXの自動生成(Modular Avatar / NDMFが必要・初期版) |
| 🔓 無料 | **Particle Live Randomizer** | Unity Play中の固定SeedとVRChatアバタービルド時のAuto Random Seedを切り替えるEditor拡張 |

必要なものだけ個別にインストールできます。

> 🔒が付いているFanbox限定ツールを使うには、パスワード認証用に以下の`com.menoustore.license`リポジトリ**も**VCCに追加してください(このリポジトリ単体はインストールしても何も機能しません。上記🔒ツールの依存パッケージとして自動で入ります):
> ```
> https://raw.githubusercontent.com/menou2846/com.menoustore.license/main/index.json
> ```
> パスワードはFanbox( https://kannazukimenou.fanbox.cc/ )の支援者限定記事で配布しています。

## VCC(VRChat Creator Companion)での導入方法

GitHubアカウント不要で追加できます。

1. VCCを開く → `Settings` → `Packages` タブ → `Add Repository`
2. 以下のURLを入力して追加:

```
https://raw.githubusercontent.com/menou2846/com.menoustore.menotool/master/index.json
```

3. 対象プロジェクトの `Manage Project` 画面に上記パッケージが個別に表示されるので、必要なものだけInstall

## Particle Live Randomizer の使い方

1. VCCで `[menotool] Particle Live Randomizer` を導入します。
2. アバターのルートで `Add Component → Meno Tools → Meno Particle Live Randomizer` を追加します。
3. 対象範囲とSeed設定を選びます。

| 設定 | 動作 |
|---|---|
| Randomize On Play | 初期値ON。Unity Play開始時に対象へランダムな固定Seedを割り当て、同じPlay中は再利用します。 |
| Auto Random Seed On Build | 初期値ON。NDMFのApply on Buildが有効な場合に、ビルド対象のParticleをAuto Random Seedへ切り替えます。 |
| Target Scope | All Particles Under Avatarは非アクティブを含むアバター内全体。Specified Rootsは登録したRoot配下が対象で、空欄なら処理しません。アバター内の参照先Sub Emitterも対象です。 |

Timelineの編集・スクラブ中はこのツールによるSeed変更はありません。Unity Play中は固定Seedで同じセッション内の巻き戻しを確認できます。Control ClipのSeedとTimeline Assetは変更しません。VRChat用ビルドでは対象のAuto Random Seedを有効にでき、設定コンポーネントはビルド対象から除去されます。Timelineから本番用Animatorへのベイクは別工程です。

依存はTimeline 1.7.6、NDMF 1.14.8以降、VRChat SDK - Avatars 3.10.5以降です。

## 開発者向け: 新バージョンの出し方

1. 変更したいパッケージの `packages/<name>/package.json` の `version` を上げてcommit・push
2. バージョンタグを作成してpush(全パッケージまとめてリリースされます)

```bash
git tag v1.2.0
git push origin v1.2.0
```

3. GitHub Actions(`.github/workflows/publish.yml`)が全パッケージをzip化し、`index.json` を更新します
4. `Actions` タブでワークフローが成功していることを確認してください

## 依存関係

- Unity 2022.3以降
- VRChat SDK - Avatars (`com.vrchat.avatars`) 3.7.0以降
