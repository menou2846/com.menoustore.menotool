# Meno Particle Live Randomizer

Unity 2022.3 / Timeline 1.7.6 / NDMF 1.14.8以降 / VRChat SDK - Avatars 3.10.5以降。SDK 3.10.6のEditorで修正を確認。

## 0.1.1

VRChat SDK Builderの事前検証で設定コンポーネントが削除対象になる問題を修正。Unity Editor内でSDKのIEditorOnlyを実装し、NDMFによるビルド用Seed設定とコンポーネント除去を維持します。

## 使い方

1. Avatarルートを選択し、Add Component → Meno Particle Live Randomizerを追加。
2. `Randomize On Play`と`Auto Random Seed On Build`をON（初期値）。
3. `Target Scope`を選択。
   - `All Particles Under Avatar`: 非アクティブを含むAvatar内の全Particle。
   - `Specified Roots`: `Specified Roots`へ対象Rootを登録。空なら処理なし。Avatar外のRootは無視。
4. 通常どおりTimelineを編集。Unity上部の▶でランダムな固定Seedを確認。
5. VRChat Build & Test / Uploadでは、NDMFがビルド対象だけをAuto Random Seedへ変更。

設定コンポーネントをSceneに追加・保存する操作はユーザーが行います。インストール時に既存SceneやPrefabは変更しません。

## 仕組み

- Edit Modeの通常編集・Timelineスクラブでは処理しません。
- Play開始時、対象Particle実体の`useAutoRandomSeed`をfalseにし、非ゼロのランダムな`randomSeed`を設定。一度のPlayでは同じSeedを再使用します。
- Timeline 1.7.6の`ParticleControlPlayable.SetRandomSeed`はAutoがfalseのParticleのSeedを保持します。この経路を使うため、Control Clipの`particleRandomSeed`表示値とTimeline Assetは変更しません。DirectorがAvatar外にあっても、対象ParticleがAvatar内なら有効です。
- 非アクティブな子Particle、指定Root外でもAvatar内の参照先Sub Emitterを含めます。循環・重複参照は一度だけ処理し、Avatar外／Prefab Assetは変更しません。
- Play前のSeedをSessionStateへ記録。Scene Reload無効時はEdit Modeへ戻った時に復元します。Domain Reloadにも対応します。SaveAssets、Scene保存、Prefab Applyは呼びません。
- NDMF Optimizing PassでBuild用AvatarにだけAutoを設定し、設定コンポーネントを除去します。NDMF Apply on PlayではAutoを設定せず、Play用固定Seedを適用します。
- Runtimeフォルダは設定とEditorへのPlay通知だけ。Editorフォルダに収集・復元・NDMF Pass・検証を分離しています。

対象はPlay開始時または対象Avatar有効化時に存在するParticleです。Play途中で別スクリプトやControl ClipのPrefabから新規生成するParticleへは、常時監視によるSeed強制を行いません。既存のScene ParticleをControl ClipのSourceへ指定する通常のライブ制作を想定しています。

NDMFのApply on Buildが有効である必要があります。VRChat本番用のAnimator／Animationへのベイクはこのツールの処理範囲外です。

## 検証

- `Meno Tools > Particle Live Randomizer > Run Self Test`。一時的なPreview Sceneで対象範囲、非アクティブ、Sub Emitter、Timelineによる固定Seed維持、同一Seed再シミュレーション、復元、Build複製のみの変更、設定OFFを検証します。
- SceneでParticleの元Seedを確認 → ▶ → Auto OFFのままSeedが変化 → 同じPlay中にTimelineを巻き戻して同じ結果 → 停止して元Seedへ復元 → 次の▶で別Seed。
- 指定Rootの内外とSub Emitterを確認。Build & Testで完成Avatarを確認。元Scene／Prefab／Timelineの差分がないことを確認。
- Enter Play Mode OptionsのDomain Reload／Scene ReloadをそれぞれON/OFFにして確認。

追加ファイル: Runtimeの設定 `.cs` と `.asmdef`、Editorの処理・Plugin・SelfTestの3つの `.cs` と `.asmdef`、このREADME（計7ファイルとUnityのmeta）。
