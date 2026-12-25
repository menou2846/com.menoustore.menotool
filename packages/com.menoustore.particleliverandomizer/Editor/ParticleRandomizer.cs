using System;
using System.Collections.Generic;
using nadena.dev.ndmf.runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MenouStore.ParticleLive.Editor
{
    [InitializeOnLoad]
    internal static class ParticleRandomizer
    {
        private const string SessionKey = "MenouStore.ParticleLive.Randomizer.Session";
        private static Session session;

        [Serializable]
        internal sealed class SavedParticle
        {
            public int id;
            public uint seed;
            public bool auto;
            public uint playSeed;
        }

        [Serializable]
        private sealed class Session
        {
            public List<SavedParticle> particles = new List<SavedParticle>();
        }

        static ParticleRandomizer()
        {
            MenoParticleLiveRandomizer.PlayActivated = ApplyPlay;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            SceneManager.sceneLoaded += (_, __) => ApplyLoaded();
        }

        internal static HashSet<ParticleSystem> Collect(MenoParticleLiveRandomizer settings, Transform avatar)
        {
            var result = new HashSet<ParticleSystem>();
            if (!settings || !avatar || EditorUtility.IsPersistent(avatar)) return result;

            void Visit(ParticleSystem particle)
            {
                if (!particle || EditorUtility.IsPersistent(particle) ||
                    !particle.transform.IsChildOf(avatar) || !result.Add(particle)) return;
                var sub = particle.subEmitters;
                for (int i = 0; i < sub.subEmittersCount; ++i) Visit(sub.GetSubEmitterSystem(i));
            }

            void VisitRoot(Transform root)
            {
                if (!root || !root.IsChildOf(avatar) || EditorUtility.IsPersistent(root)) return;
                foreach (var particle in root.GetComponentsInChildren<ParticleSystem>(true)) Visit(particle);
            }

            if (settings.targetScope == MenoParticleLiveRandomizer.TargetScope.AllParticlesUnderAvatar)
                VisitRoot(avatar);
            else if (settings.specifiedRoots != null)
                foreach (var root in settings.specifiedRoots) VisitRoot(root);
            return result;
        }

        private static IEnumerable<MenoParticleLiveRandomizer> LoadedSettings()
        {
            foreach (var settings in Resources.FindObjectsOfTypeAll<MenoParticleLiveRandomizer>())
                if (settings && settings.enabled && !EditorUtility.IsPersistent(settings) &&
                    settings.gameObject.scene.IsValid() && settings.gameObject.scene.isLoaded &&
                    !EditorSceneManager.IsPreviewScene(settings.gameObject.scene))
                    yield return settings;
        }

        private static Transform AvatarOf(MenoParticleLiveRandomizer settings)
        {
            return RuntimeUtil.FindAvatarInParents(settings.transform) ?? settings.transform;
        }

        private static void LoadSession()
        {
            if (session != null) return;
            session = JsonUtility.FromJson<Session>(SessionState.GetString(SessionKey, "{}")) ?? new Session();
        }

        private static void SaveSession() => SessionState.SetString(SessionKey, JsonUtility.ToJson(session));

        private static SavedParticle Remember(ParticleSystem particle)
        {
            LoadSession();
            var saved = session.particles.Find(p => p.id == particle.GetInstanceID());
            if (saved != null) return saved;
            saved = new SavedParticle { id = particle.GetInstanceID(), seed = particle.randomSeed,
                auto = particle.useAutoRandomSeed };
            session.particles.Add(saved);
            return saved;
        }

        internal static uint NewSeed(uint previous)
        {
            uint seed;
            do { seed = BitConverter.ToUInt32(Guid.NewGuid().ToByteArray(), 0); }
            while (seed == 0 || seed == previous);
            return seed;
        }

        internal static void SetFixedSeed(ParticleSystem particle, uint seed)
        {
            bool wasPlaying = particle.isPlaying;
            particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            particle.useAutoRandomSeed = false;
            particle.randomSeed = seed;
            if (wasPlaying && particle.gameObject.activeInHierarchy) particle.Play(false);
        }

        internal static void ApplyPlay(MenoParticleLiveRandomizer settings)
        {
            if (!Application.isPlaying || !settings || !settings.enabled || !settings.randomizeOnPlay ||
                EditorUtility.IsPersistent(settings) || !settings.gameObject.scene.IsValid() ||
                EditorSceneManager.IsPreviewScene(settings.gameObject.scene)) return;
            foreach (var particle in Collect(settings, AvatarOf(settings)))
            {
                var saved = Remember(particle);
                if (saved.playSeed == 0) saved.playSeed = NewSeed(particle.randomSeed);
                if (particle.useAutoRandomSeed || particle.randomSeed != saved.playSeed)
                    SetFixedSeed(particle, saved.playSeed);
            }
            SaveSession();
        }

        private static void ApplyLoaded()
        {
            if (!Application.isPlaying) return;
            foreach (var settings in LoadedSettings()) ApplyPlay(settings);
        }

        internal static void Restore(IEnumerable<SavedParticle> particles)
        {
            foreach (var saved in particles)
            {
                var particle = EditorUtility.InstanceIDToObject(saved.id) as ParticleSystem;
                if (!particle || EditorUtility.IsPersistent(particle)) continue;
                particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                particle.randomSeed = saved.seed;
                particle.useAutoRandomSeed = saved.auto;
            }
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                session = new Session();
                // Read only: capture before Timeline or NDMF can initialize the scene.
                foreach (var settings in LoadedSettings())
                    if (settings.randomizeOnPlay)
                        foreach (var particle in Collect(settings, AvatarOf(settings))) Remember(particle);
                SaveSession();
            }
            else if (state == PlayModeStateChange.EnteredPlayMode) ApplyLoaded();
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                LoadSession();
                if (EditorSettings.enterPlayModeOptionsEnabled &&
                    (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableSceneReload) != 0)
                    Restore(session.particles);
                session = null;
                SessionState.EraseString(SessionKey);
            }
        }

        internal static void ApplyBuild(GameObject avatar)
        {
            foreach (var settings in avatar.GetComponentsInChildren<MenoParticleLiveRandomizer>(true))
            {
                if (settings.enabled && settings.autoRandomSeedOnBuild)
                    foreach (var particle in Collect(settings, avatar.transform))
                    {
                        particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                        particle.useAutoRandomSeed = true;
                    }
                UnityEngine.Object.DestroyImmediate(settings);
            }
        }
    }
}
