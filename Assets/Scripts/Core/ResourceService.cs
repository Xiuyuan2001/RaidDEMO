using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 统一资源加载服务：开发期优先编辑器直读，出包期优先热更 AssetBundle 并回退首包 AssetBundle 与 Resources。
    /// </summary>
    public sealed class ResourceService
    {
        private readonly Dictionary<string, AssetBundle> _loadedBundles = new Dictionary<string, AssetBundle>();

        /// <summary>
        /// 加载指定路径的资源。
        /// 支持 Assets/... 路径、bundleName:assetName 路径或 Resources 相对路径。
        /// </summary>
        public UnityEngine.Object LoadAsset(string assetPath)
        {
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                return null;
            }

#if UNITY_EDITOR
            if (assetPath.StartsWith("Assets/"))
            {
                UnityEngine.Object editorAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
                if (editorAsset != null)
                {
                    return editorAsset;
                }
            }
#endif

            // 支持 "bundleName:assetName" 格式从热更或首包 AssetBundle 加载
            int sepIdx = assetPath.IndexOf(':');
            if (sepIdx > 0 && sepIdx < assetPath.Length - 1)
            {
                string bundleName = assetPath.Substring(0, sepIdx);
                string assetName = assetPath.Substring(sepIdx + 1);
                AssetBundle bundle = LoadBundle(bundleName);
                if (bundle != null)
                {
                    return bundle.LoadAsset<UnityEngine.Object>(assetName);
                }
            }

            // 回退到 Resources 加载
            return Resources.Load<UnityEngine.Object>(assetPath);
        }

        /// <summary>
        /// 按路径加载并实例化预制体。
        /// </summary>
        public GameObject InstantiatePrefab(string assetPath, Transform parent = null)
        {
            UnityEngine.Object asset = LoadAsset(assetPath);
            GameObject prefab = asset as GameObject;
            if (prefab == null)
            {
                Debug.LogWarning($"[ResourceService] 未找到可实例化的预制体: {assetPath}");
                return null;
            }

            return parent != null ? UnityEngine.Object.Instantiate(prefab, parent) : UnityEngine.Object.Instantiate(prefab);
        }

        /// <summary>
        /// 加载 AssetBundle，优先查找热更目录再回退首包目录。
        /// </summary>
        public AssetBundle LoadBundle(string bundleName)
        {
            if (string.IsNullOrWhiteSpace(bundleName))
            {
                return null;
            }

            if (_loadedBundles.TryGetValue(bundleName, out AssetBundle cached) && cached != null)
            {
                return cached;
            }

            string hotfixPath = Path.Combine(AppPaths.HotfixBundleRoot, bundleName);
            string targetPath = File.Exists(hotfixPath)
                ? hotfixPath
                : Path.Combine(AppPaths.StreamingBundleRoot, bundleName);

            if (!File.Exists(targetPath))
            {
                Debug.LogWarning($"[ResourceService] 未找到 AssetBundle: {bundleName}");
                return null;
            }

            AssetBundle bundle = AssetBundle.LoadFromFile(targetPath);
            if (bundle != null)
            {
                _loadedBundles[bundleName] = bundle;
            }

            return bundle;
        }

        /// <summary>
        /// 卸载指定 AssetBundle。
        /// </summary>
        public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects = false)
        {
            if (_loadedBundles.TryGetValue(bundleName, out AssetBundle bundle))
            {
                if (bundle != null)
                {
                    bundle.Unload(unloadAllLoadedObjects);
                }

                _loadedBundles.Remove(bundleName);
            }
        }

        /// <summary>
        /// 触发未引用资源回收。
        /// </summary>
        public void UnloadUnused()
        {
            Resources.UnloadUnusedAssets();
        }

        /// <summary>
        /// 销毁服务并卸载全部已缓存的 AssetBundle。
        /// </summary>
        public void Dispose()
        {
            foreach (KeyValuePair<string, AssetBundle> kv in _loadedBundles)
            {
                if (kv.Value != null)
                {
                    kv.Value.Unload(false);
                }
            }

            _loadedBundles.Clear();
        }
    }
}
