using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using Object = UnityEngine.Object;

namespace MenouStore.ParticleLive.Editor
{
    public static class ParticleRandomizerSelfTest
    {
        [MenuItem("Meno Tools/Particle Live Randomizer/Run Self Test")]
        public static void Run()
        {
            var scene = EditorSceneManager.NewPreviewScene();
            var graph = PlayableGraph.Create("Meno Randomizer Self Test");
            ControlPlayableAsset control = null;
            try
            {
                GameObject Make(string name, Transform parent = null)
                {
                    var go = new GameObject(name);
                    SceneManager.MoveGameObjectToScene(go, scene);
                    if (parent) go.transform.SetParent(parent);
                    return go;
                }
                ParticleSystem Particle(string name, Transform parent)
                {
                    var p = Make(name, parent).AddComponent<ParticleSystem>();
                    p.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                    p.useAutoRandomSeed = false;
                    p.randomSeed = 123;
                    return p;
                }
                var avatar = Make("Avatar");
                var settings = avatar.AddComponent<MenoParticleLiveRandomizer>();
                var root = Particle("Root", avatar.transform);
                var inactive = Particle("Inactive", root.transform);
                inactive.gameObject.SetActive(false);
                var sub = Particle("Sibling Sub Emitter", avatar.transform);
                var main = sub.main;
                main.playOnAwake = false;
                var subs = root.subEmitters;
                subs.AddSubEmitter(sub, ParticleSystemSubEmitterType.Birth, ParticleSystemSubEmitterProperties.InheritNothing);
                var excluded = Particle("Excluded", avatar.transform);
                var outside = Particle("Outside Avatar", null);
                Check(ParticleRandomizer.Collect(settings, avatar.transform).Count == 4, "All + inactive");
                settings.targetScope = MenoParticleLiveRandomizer.TargetScope.SpecifiedRoots;
                settings.specifiedRoots = new[] { root.transform, root.transform, outside.transform, null };
                var targets = ParticleRandomizer.Collect(settings, avatar.transform);
                Check(targets.Count == 3 && targets.Contains(sub) && !targets.Contains(outside), "Scope + sub-emitter + dedup");
                settings.specifiedRoots = Array.Empty<Transform>();
                Check(ParticleRandomizer.Collect(settings, avatar.transform).Count == 0, "Empty roots is no-op");
                settings.specifiedRoots = new[] { root.transform };

                uint seed = ParticleRandomizer.NewSeed(root.randomSeed);
                ParticleRandomizer.SetFixedSeed(root, seed);
                ParticleRandomizer.SetFixedSeed(sub, ParticleRandomizer.NewSeed(sub.randomSeed));
                uint subSeed = sub.randomSeed;
                control = ScriptableObject.CreateInstance<ControlPlayableAsset>();
                control.sourceGameObject.defaultValue = root.gameObject;
                control.updateDirector = false;
                control.active = false;
                control.searchHierarchy = true;
                control.particleRandomSeed = 77;
                var directorObject = Make("Director");
                directorObject.AddComponent<PlayableDirector>();
                control.CreatePlayable(graph, directorObject);
                Check(root.randomSeed == seed && sub.randomSeed == subSeed, "Timeline retains fixed seeds");
                Check(!root.useAutoRandomSeed && !sub.useAutoRandomSeed && control.particleRandomSeed == 77,
                    "Auto stays off and clip unchanged");

                root.Simulate(0.5f, false, true, true);
                var first = new ParticleSystem.Particle[root.particleCount];
                root.GetParticles(first);
                root.Simulate(0.5f, false, true, true);
                var second = new ParticleSystem.Particle[root.particleCount];
                root.GetParticles(second);
                Check(first.Length > 0 && first.Length == second.Length &&
                    first.Select(p => p.position).SequenceEqual(second.Select(p => p.position)), "Same seed re-simulation");
                graph.Destroy();

                var snapshot = new ParticleRandomizer.SavedParticle { id = root.GetInstanceID(), seed = 123, auto = false };
                ParticleRandomizer.Restore(new[] { snapshot });
                Check(root.randomSeed == 123 && !root.useAutoRandomSeed, "Seed restoration");
                Check(ParticleRandomizer.NewSeed(seed) != seed, "Next play differs");

                var clone = Object.Instantiate(avatar);
                ParticleRandomizer.ApplyBuild(clone);
                Check(clone.GetComponent<MenoParticleLiveRandomizer>() == null, "Build strips settings");
                Check(clone.transform.Find("Root").GetComponent<ParticleSystem>().useAutoRandomSeed &&
                    clone.transform.Find("Sibling Sub Emitter").GetComponent<ParticleSystem>().useAutoRandomSeed,
                    "Build auto seed including referenced sub-emitter");
                Check(!clone.transform.Find("Excluded").GetComponent<ParticleSystem>().useAutoRandomSeed,
                    "Build excludes other roots");
                Check(!root.useAutoRandomSeed && !outside.useAutoRandomSeed && avatar.GetComponent<MenoParticleLiveRandomizer>(),
                    "Source and outside unchanged");
                Object.DestroyImmediate(clone);
                settings.autoRandomSeedOnBuild = false;
                clone = Object.Instantiate(avatar);
                ParticleRandomizer.ApplyBuild(clone);
                Check(clone.GetComponentsInChildren<ParticleSystem>(true).All(p => !p.useAutoRandomSeed), "Build option off");
                Object.DestroyImmediate(clone);
                Debug.Log("Meno Particle Live Randomizer: SELF TEST PASS (scope, inactive, sub-emitter, Timeline, replay, restore, build clone, options)");
            }
            finally
            {
                if (graph.IsValid()) graph.Destroy();
                if (control) Object.DestroyImmediate(control);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("Meno Randomizer self test failed: " + name);
        }
    }
}
