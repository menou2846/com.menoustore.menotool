# Meno Tools (menotool)

menou-store が公開しているUnity / VRChat向け制作ツール集です。衣装・アバター制作、共通制作・編集補助、パーティクルライブ制作のツールをVCCから個別に導入できます。GitHubアカウントは不要です。

- このリポジトリ：[VCC導入方法](#vccvrchat-creator-companionでの導入方法) / [配布パッケージ一覧](index.json) / [更新履歴](CHANGELOG.md)
- ワールド向けツール・ギミック：[Meno World Tools](https://github.com/menou2846/com.menoustore.worldtools)
- FANBOX限定機能の共通認証：[Meno License Auth](https://github.com/menou2846/com.menoustore.license)

## 含まれるパッケージ

**インストールできること**と**実際に機能が使えること**は別です。🔒が付いているパッケージは、VCCでインストールしても、FANBOXの支援者限定記事で配布されるパスワードで認証するまではツールの本体機能が動きません(メニューを実行すると認証ウィンドウが開くだけの状態になります)。

### 衣装・アバター制作

| 配布区分 | VCCでの表示名（接頭辞 `[menotool]` は省略） | 内容 |
|---|---|---|
| 🔒 **FANBOX限定(要パスワード認証)** | **PhysBone Auto Binder** | 衣装のPhysBoneのrootTransformと、VRC Constraintのソース(1個前提)を、名前でアバター本体のボーンに自動マッチングして一括設定するEditor拡張 |
| 🔒 **FANBOX限定(要パスワード認証)** | **Color Variant Applier** | ソースプレハブのマテリアルをターゲットプレハブへパスマッチングで一括コピーする、色違い(カラバリ)量産向けEditor拡張 |
| 🔒 **FANBOX限定(要パスワード認証)** | **Folder GUID Duplicator** | フォルダ(Prefab / Animator / Material / Texture / FBXなど)を丸ごと新しいGUIDで複製し、フォルダ内どうしの参照を複製側へ付け替えるEditor拡張。フォルダ外への参照・効いていないPrefab上書き・未使用アセットの確認と修正、Animator付きPrefab単体の複製モードも搭載 |
| 🔓 無料 | **Object Name Cleanup** | オブジェクト名の一括クリーンアップ |
| 🔓 無料 | **Thumbnail Capture** | Post Processing Stack v2対応のサムネイル撮影Editor拡張(VRChat SDK不要、`com.unity.postprocessing`が必要) |
| 🔓 無料 | **Armature Path Checker** | 2つのプレハブのアーマチュア構造を比較し、指定したボーン名のパス一致をチェックするEditor拡張 |

### 共通制作・編集補助

| 配布区分 | VCCでの表示名（接頭辞 `[menotool]` は省略） | 内容 |
|---|---|---|
| 🔓 無料 | **Hierarchy Visualizer** | VRChatアバター/ワールドのヒエラルキー構造を可視化するEditor拡張(ワールドプロジェクトでも導入可)。Hierarchyをまとめて折りたたむ/展開する機能も同梱 |
| 🔓 無料 | **Prefab Grid Placer** | 選択したプレハブをグリッド配置するEditor拡張 |

### パーティクルライブ制作

| 配布区分 | VCCでの表示名（接頭辞 `[menotool]` は省略） | 内容 |
|---|---|---|
| 🔓 無料 | **Particle Live Manager** | アバターのパーティクルライブ制作を支援するEditor拡張。項目別のRecorded編集、Timeline音源プレビュー、Modular Avatar用FXの自動生成(Modular Avatar / NDMFが必要・初期版) |
| 🔓 無料 | **Particle Live Randomizer** | Unity Play中の固定SeedとVRChatアバタービルド時のAuto Random Seedを切り替えるEditor拡張 |

必要なものだけ個別にインストールできます。対応バージョン・正確なパッケージID・現在の依存関係は [VPM index](index.json) を参照してください。

> 🔒が付いているFANBOX限定ツールを使うには、パスワード認証用に以下の`com.menoustore.license`リポジトリ**も**VCCに追加してください(このリポジトリ単体はインストールしても何も機能しません。上記🔒ツールの依存パッケージとして自動で入ります):
> ```
> https://raw.githubusercontent.com/menou2846/com.menoustore.license/main/index.json
> ```
> パスワードはFANBOX( https://kannazukimenou.fanbox.cc/ )の支援者限定記事で配布しています。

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

- Unity 2022.3以降。SDKやその他の依存関係はパッケージごとに異なります。
- Hierarchy Visualizer：VRChat SDK - Base 3.7.0以降（アバター／ワールド対応）。
- PhysBone Auto Binder：VRChat SDK - Avatars 3.7.0以降、共通認証。
- Thumbnail Capture：Post Processing Stack v2 (`com.unity.postprocessing` 3.2.2)。VRChat SDK不要。
- Particle Live Manager：VRChat SDK - Avatars 3.10.5以降、Timeline 1.7.6、Modular Avatar 1.18.7以降、NDMF 1.14.8以降。
- Particle Live Randomizer：VRChat SDK - Avatars 3.10.5以降、Timeline 1.7.6、NDMF 1.14.8以降。
- その他のツールも含め、詳細な依存バージョン範囲は各 `package.json` / [index.json](index.json) を確認してください。

**ドキュメントのみの変更では配布タグやPublishワークフローを実行しないでください。**
