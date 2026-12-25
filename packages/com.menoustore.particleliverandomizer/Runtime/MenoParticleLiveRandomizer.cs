using System;
using UnityEngine;

namespace MenouStore.ParticleLive
{
    [AddComponentMenu("Meno Tools/Meno Particle Live Randomizer")]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-32000)]
    public sealed class MenoParticleLiveRandomizer : MonoBehaviour
#if UNITY_EDITOR
        , VRC.SDKBase.IEditorOnly
#endif
    {
        public enum TargetScope { AllParticlesUnderAvatar, SpecifiedRoots }

        [Tooltip("Unity Play開始時に固定Seedをランダム化。Timeline Assetは変更しません。")]
        public bool randomizeOnPlay = true;
        [Tooltip("NDMFビルド対象のParticleだけAuto Random SeedをONにします。")]
        public bool autoRandomSeedOnBuild = true;
        public TargetScope targetScope;
        [Tooltip("Avatar内のRootだけが有効。空欄の場合は処理しません。参照先Sub EmitterもAvatar内に限定します。")]
        public Transform[] specifiedRoots = Array.Empty<Transform>();

#if UNITY_EDITOR
        // Editor assembly owns all processing; this component is removed on build.
        public static Action<MenoParticleLiveRandomizer> PlayActivated;

        private void OnEnable()
        {
            if (Application.isPlaying) PlayActivated?.Invoke(this);
        }
#endif
    }
}
