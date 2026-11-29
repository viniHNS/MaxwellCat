using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace viniHNS.MaxwellCat
{
    // maxwellcat.bundle holds the Maxwell prefab: mesh, materials, collider and his song.
    // It is loaded once and kept for the whole session, since every hideout load instantiates it.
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

        private static AssetBundle _bundle;

        public static GameObject Prefab { get; private set; }

        public static bool Failed { get; private set; }

        public static IEnumerator Load()
        {
            string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), FileName);
            if (!File.Exists(path))
            {
                Fail($"{FileName} not found next to the plugin ({path})");
                yield break;
            }

            // Looked up before the bundle is loaded, so the names can only resolve to the game's shaders.
            var native = new Dictionary<string, Shader>();
            foreach (string name in GameShaders)
            {
                Shader shader = Shader.Find(name);
                if (shader != null)
                {
                    native[name] = shader;
                }
            }

            AssetBundleCreateRequest bundleRequest = AssetBundle.LoadFromFileAsync(path);
            yield return bundleRequest;
            _bundle = bundleRequest.assetBundle;
            if (_bundle == null)
            {
                Fail($"could not open {path}");
                yield break;
            }

            AssetBundleRequest prefabRequest = _bundle.LoadAssetAsync<GameObject>(PrefabName);
            yield return prefabRequest;
            Prefab = prefabRequest.asset as GameObject;
            if (Prefab == null)
            {
                Fail($"{FileName} has no {PrefabName} prefab");
                Unload();
                yield break;
            }

            foreach (Renderer renderer in Prefab.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material != null && native.TryGetValue(material.shader.name, out Shader shader))
                    {
                        material.shader = shader;
                    }
                }
            }
        }

        public static void Unload()
        {
            Prefab = null;
            if (_bundle != null)
            {
                _bundle.Unload(true);
                _bundle = null;
            }
        }

        private static void Fail(string message)
        {
            Failed = true;
            Plugin.LogSource.LogError($"Maxwell is disabled: {message}");
        }
    }
}
