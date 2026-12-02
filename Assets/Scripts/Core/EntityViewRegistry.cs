using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 实体视图注册中心：维护逻辑实体 ID 与 Unity 场景 EntityView 的一对一映射，
    /// 供 Lua 侧 ECS ViewSyncSystem 与 MotorMoveSystem 通过整数 ID 驱动表现与物理位移。
    /// </summary>
    public sealed class EntityViewRegistry
    {
        private readonly ResourceService _resourceService;
        private readonly Dictionary<int, EntityView> _views = new Dictionary<int, EntityView>();

        public EntityViewRegistry(ResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        public int ActiveCount => _views.Count;

        /// <summary>
        /// 为指定实体实例化预制体并注册到视图表；若同 ID 已存在旧视图则先销毁替换。
        /// </summary>
        public bool SpawnView(int entityId, string prefabPath, Vector3 position, float yaw)
        {
            if (entityId <= 0 || string.IsNullOrWhiteSpace(prefabPath))
            {
                return false;
            }

            if (_views.ContainsKey(entityId))
            {
                DestroyView(entityId);
            }

            GameObject go = _resourceService.InstantiatePrefab(prefabPath);
            if (go == null)
            {
                return false;
            }

            go.name = $"{go.name.Replace("(Clone)", string.Empty)}_E{entityId}";
            EntityView view = go.GetComponent<EntityView>();
            if (view == null)
            {
                view = go.AddComponent<EntityView>();
            }

            view.BindEntity(entityId);
            view.SetPosition(position);
            view.SetYaw(yaw);

            _views[entityId] = view;
            return true;
        }

        /// <summary>
        /// 销毁并注销指定实体的场景视图。
        /// </summary>
        public void DestroyView(int entityId)
        {
            if (!_views.TryGetValue(entityId, out EntityView view))
            {
                return;
            }

            _views.Remove(entityId);
            DestroyGameObjectSafe(view != null ? view.gameObject : null);
        }

        public bool HasView(int entityId)
        {
            return _views.TryGetValue(entityId, out EntityView view) && view != null;
        }

        public Transform GetViewTransform(int entityId)
        {
            if (_views.TryGetValue(entityId, out EntityView view) && view != null)
            {
                return view.transform;
            }

            return null;
        }

        /// <summary>
        /// 驱动指定实体进行水平物理移动，并通过 out 参数回传最新世界坐标，避免 Vector3 跨语言分配。
        /// </summary>
        public bool MoveEntity(int entityId, float dx, float dz, float dt, out float newX, out float newY, out float newZ)
        {
            if (_views.TryGetValue(entityId, out EntityView view) && view != null)
            {
                Vector3 pos = view.MoveHorizontal(dx, dz, dt);
                newX = pos.x;
                newY = pos.y;
                newZ = pos.z;
                return true;
            }

            newX = 0f;
            newY = 0f;
            newZ = 0f;
            return false;
        }

        public void SetPosition(int entityId, float x, float y, float z)
        {
            if (_views.TryGetValue(entityId, out EntityView view) && view != null)
            {
                view.SetPosition(new Vector3(x, y, z));
            }
        }

        public void SetYaw(int entityId, float yaw)
        {
            if (_views.TryGetValue(entityId, out EntityView view) && view != null)
            {
                view.SetYaw(yaw);
            }
        }

        public void SetHighlight(int entityId, bool highlighted)
        {
            if (_views.TryGetValue(entityId, out EntityView view) && view != null)
            {
                view.SetHighlighted(highlighted);
            }
        }

        public void SetVisualState(int entityId, string stateName)
        {
            if (_views.TryGetValue(entityId, out EntityView view) && view != null)
            {
                view.SetVisualState(stateName);
            }
        }

        /// <summary>
        /// 切换玩法状态或退出局内时批量清理全部实体视图。
        /// </summary>
        public void ClearAll()
        {
            foreach (KeyValuePair<int, EntityView> kv in _views)
            {
                if (kv.Value != null)
                {
                    DestroyGameObjectSafe(kv.Value.gameObject);
                }
            }

            _views.Clear();
        }

        private static void DestroyGameObjectSafe(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(go);
            }
            else
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
