using System;
using System.Collections.Generic;
using System.IO;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace viniHNS.MaxwellCat
{
    // maxwellcat.bundle holds the Maxwell prefab: mesh, materials, collider and his song.
    // It is loaded the first time he shows up and kept for the whole session, since every hideout
    // load instantiates it.
    internal static class MaxwellBundle
    {
        public const string FileName = "maxwellcat.bundle";
        private const string PrefabName = "MaxwellCat";

        // Shaders the prefab's materials use. The bundle carries its own copies; the game's are swapped
        // in so Maxwell is lit exactly like the hideout around him.
        private static readonly string[] GameShaders =
        {
            "p0/Bumped Specular",
            "p0/Cutout/Bumped Diffuse"
        };

        private static bool _failed;

        public static GameObject Prefab { get; private set; }

        // Called with the hideout already loaded, so its shaders are in memory. False if the bundle is unusable.
        public static bool Load()
        {
            if (Prefab != null)
            {
                return true;
            }

            if (_failed)
            {
                return false;
            }

            string path = Path.Combine(Path.GetDirectoryName(typeof(MaxwellBundle).Assembly.Location), FileName);
            if (!File.Exists(path))
            {
                return Fail($"{FileName} not found next to the plugin ({path})");
            }

            // Looked up before the bundle is loaded, so only the game's shaders can match. The game has two
            // different "p0/Bumped Specular": the materials are made for the one with _SpecVals and _DefVals.
            var native = new Dictionary<string, Shader>();
            foreach (Shader shader in Resources.FindObjectsOfTypeAll<Shader>())
            {
                if (Array.IndexOf(GameShaders, shader.name) >= 0 && shader.FindPropertyIndex("_SpecVals") >= 0)
                {
                    native[shader.name] = shader;
                }
            }

            foreach (string name in GameShaders)
            {
                if (!native.ContainsKey(name))
                {
                    Plugin.LogSource.LogWarning($"Shader {name} not found in the game, using the bundle's copy");
                }
            }

            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            if (bundle == null)
            {
                return Fail($"could not open {path}");
            }

            GameObject prefab = bundle.LoadAsset<GameObject>(PrefabName);
            if (prefab == null)
            {
                bundle.Unload(true);
                return Fail($"{FileName} has no {PrefabName} prefab");
            }

            foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material != null && native.TryGetValue(material.shader.name, out Shader shader))
                    {
                        material.shader = shader;
                    }
                }
            }

            Prefab = prefab;
            return true;
        }

        private static bool Fail(string message)
        {
            _failed = true;
            Plugin.LogSource.LogError($"Maxwell is disabled: {message}");
            return false;
        }
    }
}
