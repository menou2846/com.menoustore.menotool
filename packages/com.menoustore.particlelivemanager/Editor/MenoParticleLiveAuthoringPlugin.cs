using System.Linq;
using UnityEditor;
using UnityEngine;
using nadena.dev.ndmf;
using UnityEditor.Animations;
using nadena.dev.modular_avatar.core;
using VRC.SDK3.Avatars.Components;

[assembly: ExportsPlugin(typeof(Menou.ParticleLiveManager.MenoParticleLiveAuthoringPlugin))]

namespace Menou.ParticleLiveManager
{
    public sealed class MenoParticleLiveAuthoringPlugin : Plugin<MenoParticleLiveAuthoringPlugin>
    {
        internal const string Label = "MenoParticleLiveAuthoring";
        internal const string OwnerPrefix = "MenoParticleLiveOwner_";
        public override string QualifiedName => "menou.particle-live-manager.authoring";
        public override string DisplayName => "[menotool] Particle Live Manager";
        internal static bool IsAuthoring(UnityEngine.Object controller) => controller && AssetDatabase.GetLabels(controller).Contains(Label);
        internal static void StripControllers(GameObject avatar)
        {
            var targets = avatar.GetComponentsInChildren<Animator>(true).Where(a => IsAuthoring(a.runtimeAnimatorController)).ToArray();
            foreach (var group in targets.GroupBy(a => a.transform.parent.parent))
            {
                var root = group.Key;
                var canonical = root.GetComponent<ModularAvatarMergeAnimator>();
                if (!canonical) throw new System.InvalidOperationException("直接参照ライブのMAルートがありません。");
                // Old exported assets remain as backups; never merge them alongside the latest recording.
                foreach (var label in group.SelectMany(a => AssetDatabase.GetLabels(a.runtimeAnimatorController)).Where(l => l.StartsWith(OwnerPrefix)).Distinct())
                {
                    var profile = AssetDatabase.LoadAssetAtPath<MenoParticleLiveProfile>(AssetDatabase.GUIDToAssetPath(label.Substring(OwnerPrefix.Length)));
                    if (profile && profile.generatedController)
                        foreach (var old in root.GetComponentsInChildren<ModularAvatarMergeAnimator>(true).Where(m => m != canonical && m.animator == profile.generatedController)) old.animator = null;
                }
                var live = new AnimationClip { name = "MenoLive_BuildOnly", frameRate = 60 };
                var reset = new AnimationClip { name = "MenoLive_ResetBuildOnly", frameRate = 60 };
                foreach (var animator in group)
                {
                    var sourceController = animator.runtimeAnimatorController as AnimatorController;
                    if (!sourceController || sourceController.layers.Length != 1 || sourceController.layers[0].stateMachine.states.Length != 1)
                        throw new System.InvalidOperationException("Recorded Controllerの構造が変更されています。");
                    var source = sourceController.layers[0].stateMachine.states[0].state.motion as AnimationClip;
                    if (!source) throw new System.InvalidOperationException("Recorded Clipがありません。");
                    var prefix = AnimationUtility.CalculateTransformPath(animator.transform, root);
                    foreach (var binding in AnimationUtility.GetCurveBindings(source))
                    {
                        var target = binding; target.path = prefix + (binding.path.Length > 0 ? "/" + binding.path : "");
                        var curve = AnimationUtility.GetEditorCurve(source, binding);
                        AnimationUtility.SetEditorCurve(live, target, curve);
                        AnimationUtility.SetEditorCurve(reset, target, AnimationCurve.Constant(0, 1f / 60, curve.Evaluate(0)));
                    }
                    foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(source))
                    {
                        var target = binding; target.path = prefix + (binding.path.Length > 0 ? "/" + binding.path : "");
                        var keys = AnimationUtility.GetObjectReferenceCurve(source, binding);
                        AnimationUtility.SetObjectReferenceCurve(live, target, keys);
                        if (keys.Length > 0) AnimationUtility.SetObjectReferenceCurve(reset, target, new[] { new ObjectReferenceKeyframe { time = 0, value = keys[0].value } });
                    }
                }
                var controller = new AnimatorController { name = "MenoLive_DirectBuild" };
                controller.AddLayer("MenoLive_Performance");
                const string parameter = "パーティクルライブSW";
                controller.AddParameter(parameter, AnimatorControllerParameterType.Bool);
                var layers = controller.layers; layers[0].defaultWeight = 1; controller.layers = layers;
                var sm = controller.layers[0].stateMachine;
                var off = sm.AddState("OFF"); off.motion = reset; off.writeDefaultValues = false;
                var on = sm.AddState("ON"); on.motion = live; on.writeDefaultValues = false;
                sm.defaultState = off;
                var start = off.AddTransition(on); start.hasExitTime = false; start.duration = 0; start.AddCondition(AnimatorConditionMode.If, 0, parameter);
                var stop = on.AddTransition(off); stop.hasExitTime = false; stop.duration = 0; stop.AddCondition(AnimatorConditionMode.IfNot, 0, parameter);
                var go = new GameObject("MenoLive_BuildOnly"); go.transform.SetParent(root, false);
                var merge = go.AddComponent<ModularAvatarMergeAnimator>();
                merge.animator = controller; merge.layerType = VRCAvatarDescriptor.AnimLayerType.FX;
                merge.pathMode = MergeAnimatorPathMode.Relative; merge.relativePathRoot.Set(root.gameObject);
                merge.mergeAnimatorMode = MergeAnimatorMode.Append;
                merge.matchAvatarWriteDefaults = true; merge.deleteAttachedAnimator = false;
            }
            foreach (var animator in targets) animator.runtimeAnimatorController = null;
        }
        protected override void Configure()
        {
            InPhase(BuildPhase.Resolving).BeforePlugin("nadena.dev.modular-avatar")
                .Run("Integrate latest Recorded clips into FX", ctx => StripControllers(ctx.AvatarRootObject));
        }
    }
}
