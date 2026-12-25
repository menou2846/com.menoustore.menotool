using nadena.dev.ndmf;
using UnityEditor;

[assembly: ExportsPlugin(typeof(MenouStore.ParticleLive.Editor.ParticleRandomizerPlugin))]

namespace MenouStore.ParticleLive.Editor
{
    public sealed class ParticleRandomizerPlugin : Plugin<ParticleRandomizerPlugin>
    {
        public override string QualifiedName => "menoustore.particle-live-randomizer";
        public override string DisplayName => "Meno Particle Live Randomizer";

        protected override void Configure()
        {
            InPhase(BuildPhase.Optimizing)
                .AfterPlugin("nadena.dev.modular-avatar")
                .Run("Finalize particle seeds", ctx =>
                {
                    // NDMF Apply on Play invokes the same build pipeline; do not turn Auto on there.
                    if (EditorApplication.isPlayingOrWillChangePlaymode)
                    {
                        foreach (var settings in ctx.AvatarRootObject
                                     .GetComponentsInChildren<MenoParticleLiveRandomizer>(true))
                            ParticleRandomizer.ApplyPlay(settings);
                    }
                    else ParticleRandomizer.ApplyBuild(ctx.AvatarRootObject);
                });
        }
    }
}
