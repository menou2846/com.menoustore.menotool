# Meno Tools 使い方ガイド

各ツールの使い方をまとめたページです。導入方法とVCCのURLは[README](../README.md#vccvrchat-creator-companionでの導入方法)を参照してください。

🔒は使用時にFANBOXのパスワード認証が必要なツール、🔓は無料のツールです。

| 分類 | ツール | 開き方 |
|---|---|---|
| 衣装・アバター制作 | 🔒 [PhysBone Auto Binder](#physbone-auto-binder) | `Meno Tools > PhysBone・Constraint自動設定` |
| 衣装・アバター制作 | 🔒 [Color Variant Applier](#color-variant-applier) | `Meno Tools > カラバリ マテリアル一括コピー` |
| 衣装・アバター制作 | 🔒 [Folder GUID Duplicator](#folder-guid-duplicator) | `Meno Tools > フォルダ複製・参照チェック` |
| 衣装・アバター制作 | 🔓 [Object Name Cleanup](#object-name-cleanup) | `Meno Tools > オブジェクト名の一括クリーンアップ` |
| 衣装・アバター制作 | 🔓 [Thumbnail Capture](#thumbnail-capture) | `Meno Tools > サムネイル撮影` |
| 衣装・アバター制作 | 🔓 [Armature Path Checker](#armature-path-checker) | `Meno Tools > アーマチュア構造の比較チェック` |
| 共通制作・編集補助 | 🔓 [Hierarchy Visualizer](#hierarchy-visualizer) | 導入すると自動で表示（折りたたみは `Meno Tools > ヒエラルキー`） |
| 共通制作・編集補助 | 🔓 [Prefab Grid Placer](#prefab-grid-placer) | `Meno Tools > 選択オブジェクトをグリッド整列` |
| パーティクルライブ制作 | 🔓 [Particle Live Manager](#particle-live-manager) | `Meno Tools > パーティクルライブ制作` |
| パーティクルライブ制作 | 🔓 [Particle Live Randomizer](#particle-live-randomizer) | `Add Component > Meno Tools > Meno Particle Live Randomizer` |

## 🔒ツールの認証

1. 🔒ツールのメニューを開くと、未認証の場合は認証ウィンドウが開きます。
2. [FANBOX](https://kannazukimenou.fanbox.cc/)の支援者限定記事にあるパスワードを入力します。
3. 認証後、もう一度メニューを開くとツールを使えます。

---

## PhysBone Auto Binder

衣装のPhysBoneの `rootTransform` と、VRC Constraintのソースを、名前が一致するアバター側のボーンへまとめて設定します。

1. `Armature Root` にアバター側のアーマチュア、`衣装 Root` に衣装のルートを指定します。
2. `Scan（名前でボーンを検索）` を押し、一覧で「現在」と「候補」を確認します。
3. `Apply` を押すと、候補が見つかったものだけ設定します。

探すボーン名は、オブジェクト名から次のように決まります。

| オブジェクト名の例 | 探すボーン名 |
|---|---|
| `PB_胸` | `胸` |
| `PB-[LeftArm]` | `LeftArm` |
| それ以外 | オブジェクト名そのまま |

- すでに設定されている値も、候補があれば上書きします。
- VRC Constraintはソースが1個のものだけに対応しています。1個でないものが含まれると `Apply` を押せないので、直してから `Scan` し直してください。
- 同じ名前のボーンが複数ある場合は、最初に見つかったものを使います。

## Color Variant Applier

色違いのプレハブを作るときに、元（Source）のマテリアルを別のプレハブ（Target）へまとめてコピーします。

1. `Source Prefabs` と `Target Prefabs` に、Projectのプレハブを**同じ順番**で登録します。1番目どうし、2番目どうしが組になります。
2. 必要に応じて「パーティクルのマテリアルもコピー」「プレハブ名を変更する」を切り替えます。
3. `実行：ペア順にマテリアルを反映` を押し、ログで結果を確認します。

- 階層のパスが同じRendererへコピーします。パスが合わないものは、同じ種類のRendererへ順番に割り当てるため、ログで対応を確認してください。
- **Targetのプレハブファイルを直接上書き保存します。** 実行前にバックアップを取ってください。
- 登録した組み合わせはプリセットとして `Assets/MenoTools/Presets` に保存できます。

## Folder GUID Duplicator

フォルダを丸ごと新しいGUIDで複製し、フォルダ内どうしの参照を複製側へ付け替えます。フォルダ外への参照を調べて直す機能もあります。

1. `複製元フォルダ` と `保存先の親フォルダ` を指定します。
2. `複製対象を調べる` で内容を確認し、`新しいGUIDで複製` を押します。
3. 新しい衣装には、必ず複製先フォルダのものを使います。

- `Project Settings > Editor > Asset Serialization` を `Force Text` にしておく必要があります。
- 複製元のフォルダは変更しません。スクリプトとシェーダーは複製せず、元のものを共有します。

参照チェックの手順、複製されるもの・されないもの、制限は[詳しい説明](../packages/com.menoustore.animatorprefabduplicator/README.md)にあります。

## Object Name Cleanup

Blenderなどから持ち込んだメッシュの、名前の末尾に付いた `.001` のような番号を削除し、Boundsをそろえます。

1. Hierarchyで対象のオブジェクトを選択します。子も含めて処理します。
2. 実行する項目（`.数字` の削除 / Bounds設定）を選びます。
3. `選択中のオブジェクトを処理` を押し、Change Logで結果を確認します。

- 変更するのはSkinnedMeshRendererが付いたオブジェクトだけです。
- Boundsは中心 `(0,0,0)`、サイズ `(2,2,2)` になります。
- `Ctrl+Z` で元に戻せます。

## Thumbnail Capture

Post Processing Stack v2の効果を含めて、サムネイル用のPNG画像を撮影します。

1. `カメラ位置` か `シーン位置（現在の視点）` を選びます。`カメラ位置` の場合は撮影カメラを指定します。
2. 解像度、背景（カメラ設定のまま / Skybox / 単色 / 透明）、スーパーサンプリングを設定します。
3. 出力先とファイル名を確認し、`撮影する` を押します。

- 初期の出力先は `Assets/MenoTools/ThumbnailCapture/Output` です。ファイル名には撮影日時が付きます。
- `シーン位置` で効果が写らないときは、Sceneビューの Effects メニューでPost Processingの表示がONか確認してください。
- 透明背景では、ブルームなどの効果で縁がにじむことがあります。
- 高解像度で失敗する場合は、スーパーサンプリングか解像度を下げてください。

## Armature Path Checker

2つのプレハブで、指定したボーンが同じ階層にあるかを調べます。プレハブは変更しません。

1. `Prefab A` と `Prefab B` に、Projectのプレハブを指定します。
2. `追加ボーン名` に調べたいボーン名を入力し、`↑ リファレンスに追加` を押します。
3. `比較実行` を押します。

| 結果 | 意味 |
|---|---|
| ◎ 一致 | 両方の同じパスにある |
| ⚠ パス不一致 | 両方にあるが、親の構造が違う |
| ❌ 欠落 / 存在しない | 片方、または両方に見つからない |

- 比較するのは登録したボーン名だけです。1つも登録していないと結果は表示されません。
- ボーン名の一覧はプリセットとして保存できます。

## Hierarchy Visualizer

導入するだけで、Hierarchyの各行にコンポーネントのアイコンと色が付きます。

| 色 | 意味 |
|---|---|
| 紫 | メッシュ名の末尾が `.001` のような番号 / VRC Constraintがある |
| オレンジ | メッシュのBoundsが標準値（中心0・サイズ2）と違う / VRC Constraintのソースが空 |
| 赤ピンク | PhysBoneの `rootTransform` が未設定 |
| 緑 | PhysBoneがある |
| 黄 | PhysBone Colliderがある |
| シアン | Unity標準のConstraint（Parent / Position / Rotation / Scale）がある |
| グレー | 非アクティブ |

- 複数当てはまる場合は、優先度の高い1色だけを表示します。
- 名前の先頭に `[Red]` `[Green]` `[Blue]` を付けると、手動で色を付けられます（上の色が優先されます）。
- `Meno Tools > ヒエラルキー` から、すべて折りたたむ・すべて展開する・折りたたみ設定を使えます。Hierarchyの右クリックメニューからは、選択中のものだけを折りたためます。

## Prefab Grid Placer

Hierarchyで選択したオブジェクトを、一列またはグリッド状に並べます。

1. Hierarchyで並べたいオブジェクトを複数選択します。
2. 配置モード、開始位置、間隔を設定します。グリッドの場合は列数も指定します。
3. `選択中オブジェクトを並べる` を押します。

| 配置モード | 並び方 |
|---|---|
| X / Y / Z | その軸に沿って一列 |
| GridXY / GridXZ / GridYZ | その平面にグリッド（床に並べるならGridXZ） |

- 位置はワールド座標です。親と子を同時に選んだ場合は、親だけを動かします。
- 「回転はそのまま」をOFFにすると、回転が0に戻ります。
- 名前順は文字の順番です。`10` が `2` より前に来るため、`02` のように桁をそろえてください。
- 「Undo対応」がONなら `Ctrl+Z` で元に戻せます。

## Particle Live Manager

アバターのパーティクルライブ制作を支援します。Modular AvatarとNDMFが必要な初期版です。

1. アバター、ライブ表示名、音源を指定し、`制作を始める` を押します。
2. particle / skybox / FX の各項目の編集ボタンを押し、Animationウィンドウの赤い●で録画します。
3. `アバター用データを作成・更新` を押します。
4. Sceneは自動保存されないので、手動で保存します。

- Control TrackによるParticleの再生は確認用で、アバター用には変換されません。

導入時の注意、対応していない条件、検証範囲は[詳しい説明](../packages/com.menoustore.particlelivemanager/README.md)にあります。

## Particle Live Randomizer

パーティクルの乱数（Seed）を、Unityの再生中は固定し、VRChat用のビルドでは毎回変わる設定に切り替えます。

1. アバターのルートに `Add Component > Meno Tools > Meno Particle Live Randomizer` を追加します。
2. 対象範囲とSeed設定を選びます。
3. Unityの▶で確認し、通常どおりBuild & Testまたはアップロードします。

| 設定 | 動作 |
|---|---|
| Randomize On Play | 初期値ON。再生開始時にランダムなSeedを割り当て、再生中は同じSeedを使います。巻き戻しても同じ見た目になります。 |
| Auto Random Seed On Build | 初期値ON。ビルド対象のParticleをAuto Random Seedへ切り替えます。NDMFのApply on Buildが有効である必要があります。 |
| Target Scope | `All Particles Under Avatar` は非アクティブを含むアバター全体。`Specified Roots` は登録したRoot配下だけで、空欄なら何もしません。 |

- Timelineの編集・スクラブ中はSeedを変更しません。Timeline Assetも変更しません。
- 設定コンポーネントはビルド時に取り除かれます。
- Timelineから本番用Animatorへの変換は行いません。

仕組みと確認方法は[詳しい説明](../packages/com.menoustore.particleliverandomizer/README.md)にあります。
