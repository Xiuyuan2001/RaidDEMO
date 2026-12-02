using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 特效播放服务，基于对象池自动定时回收，避免协程产生的 GC 分配。
    /// </summary>
    public sealed class VfxService
    {
        private struct ActiveVfx
        {
            public string Key;
            public GameObject Instance;
            public float RemainingTime;
        }

        private readonly PoolManager _poolManager;
        private readonly List<ActiveVfx> _activeList = new List<ActiveVfx>();

        public VfxService(PoolManager poolManager)
        {
            _poolManager = poolManager;
        }

        public GameObject Play(string assetPath, Vector3 position, Quaternion rotation, float duration = 1.5f)
        {
            if (_poolManager == null || string.IsNullOrWhiteSpace(assetPath))
            {
                return null;
            }

            GameObject go = _poolManager.Spawn(assetPath, position, rotation);
            if (go == null)
            {
                return null;
            }

            _activeList.Add(new ActiveVfx
            {
                Key = assetPath,
                Instance = go,
                RemainingTime = Mathf.Max(0.05f, duration)
            });

            return go;
        }

        public void Tick(float dt)
        {
            for (int i = _activeList.Count - 1; i >= 0; i--)
            {
                ActiveVfx item = _activeList[i];
                item.RemainingTime -= dt;
                if (item.RemainingTime <= 0f || item.Instance == null)
                {
                    if (item.Instance != null)
                    {
                        _poolManager.Despawn(item.Key, item.Instance);
                    }

                    _activeList.RemoveAt(i);
                }
                else
                {
                    _activeList[i] = item;
                }
            }
        }

        public void ClearAll()
        {
            for (int i = _activeList.Count - 1; i >= 0; i--)
            {
                ActiveVfx item = _activeList[i];
                if (item.Instance != null && _poolManager != null)
                {
                    _poolManager.Despawn(item.Key, item.Instance);
                }
            }

            _activeList.Clear();
        }
    }
}
