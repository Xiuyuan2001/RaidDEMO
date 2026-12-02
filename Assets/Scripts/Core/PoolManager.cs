using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 通用 GameObject 对象池，服务于子弹、特效、飘字与表现体复用。
    /// </summary>
    public sealed class PoolManager
    {
        private readonly Dictionary<string, Stack<GameObject>> _pools = new Dictionary<string, Stack<GameObject>>();
        private readonly ResourceService _resourceService;
        private Transform _poolRoot;

        public PoolManager(ResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        private Transform EnsureRoot()
        {
            if (_poolRoot == null)
            {
                var rootGo = new GameObject("[ObjectPool]");
                if (Application.isPlaying)
                {
                    UnityEngine.Object.DontDestroyOnLoad(rootGo);
                }

                _poolRoot = rootGo.transform;
            }

            return _poolRoot;
        }

        /// <summary>
        /// 从对象池取出或按资源路径实例化一个对象。
        /// </summary>
        public GameObject Spawn(string key, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            GameObject instance = PopAvailable(key);
            if (instance == null)
            {
                instance = _resourceService != null ? _resourceService.InstantiatePrefab(key, parent) : null;
                if (instance == null)
                {
                    return null;
                }
            }
            else
            {
                instance.transform.SetParent(parent, false);
            }

            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);
            return instance;
        }

        /// <summary>
        /// 将对象归还至指定 key 的对象池。
        /// </summary>
        public void Despawn(string key, GameObject instance)
        {
            if (instance == null || string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            instance.SetActive(false);
            instance.transform.SetParent(EnsureRoot(), false);

            if (!_pools.TryGetValue(key, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                _pools[key] = stack;
            }

            stack.Push(instance);
        }

        /// <summary>
        /// 查询指定对象池当前空闲数量。
        /// </summary>
        public int GetInactiveCount(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || !_pools.TryGetValue(key, out Stack<GameObject> stack))
            {
                return 0;
            }

            return stack.Count;
        }

        /// <summary>
        /// 清空并销毁全部池中对象。
        /// </summary>
        public void ClearAll()
        {
            foreach (KeyValuePair<string, Stack<GameObject>> kv in _pools)
            {
                while (kv.Value.Count > 0)
                {
                    GameObject go = kv.Value.Pop();
                    if (go != null)
                    {
                        DestroyObject(go);
                    }
                }
            }

            _pools.Clear();

            if (_poolRoot != null)
            {
                DestroyObject(_poolRoot.gameObject);
                _poolRoot = null;
            }
        }

        private GameObject PopAvailable(string key)
        {
            if (!_pools.TryGetValue(key, out Stack<GameObject> stack))
            {
                return null;
            }

            while (stack.Count > 0)
            {
                GameObject candidate = stack.Pop();
                if (candidate != null)
                {
                    return candidate;
                }
            }

            return null;
        }

        private static void DestroyObject(UnityEngine.Object obj)
        {
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(obj);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }
    }
}
