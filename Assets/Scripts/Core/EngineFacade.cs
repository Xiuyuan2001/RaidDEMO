using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Core
{
    /// <summary>
    /// 面向 Lua 与上层模块的统一 C# 引擎底座门面，位于 Game.Core 中以便 XLua.Runtime 无循环依赖地生成导出代码。
    /// 所有高频调用尽量暴露扁平值类型参数与返回值，降低跨语言结构体封送开销。
    /// </summary>
    public static class EngineFacade
    {
        public static ResourceService Resource { get; private set; }
        public static PoolManager Pool { get; private set; }
        public static InputService Input { get; private set; }
        public static CameraService Camera { get; private set; }
        public static AudioService Audio { get; private set; }
        public static VfxService Vfx { get; private set; }
        public static UIRootCanvas UIRoot { get; private set; }
        public static EntityViewRegistry EntityViews { get; private set; }

        public static bool IsInitialized { get; private set; }

        /// <summary>
        /// 初始化全部基础引擎服务。
        /// </summary>
        public static void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            Resource = new ResourceService();
            Pool = new PoolManager(Resource);
            Input = new InputService();
            Camera = new CameraService();
            Audio = new AudioService(Resource);
            Vfx = new VfxService(Pool);
            UIRoot = new UIRootCanvas();
            EntityViews = new EntityViewRegistry(Resource);
            IsInitialized = true;
        }

        /// <summary>
        /// 每帧驱动需要 C# 侧高频更新的轻量服务（如特效回收）。
        /// </summary>
        public static void TickUpdate(float dt)
        {
            if (!IsInitialized)
            {
                return;
            }

            Vfx?.Tick(dt);
        }

        /// <summary>
        /// 每帧末驱动俯视角相机平滑跟随与震屏。
        /// </summary>
        public static void TickLateUpdate(float dt)
        {
            if (!IsInitialized)
            {
                return;
            }

            Camera?.TickLateUpdate(dt);
        }

        /// <summary>
        /// 释放全部基础引擎服务。
        /// </summary>
        public static void Shutdown()
        {
            if (!IsInitialized)
            {
                return;
            }

            EntityViews?.ClearAll();
            Vfx?.ClearAll();
            Pool?.ClearAll();
            Audio?.Dispose();
            UIRoot?.Dispose();
            Resource?.Dispose();

            EntityViews = null;
            Vfx = null;
            Pool = null;
            Input = null;
            Camera = null;
            Audio = null;
            UIRoot = null;
            Resource = null;
            IsInitialized = false;
        }

        // --- 输入与相机扁平接口 ---

        public static void GetMoveAxis(out float x, out float y)
        {
            if (Input == null)
            {
                x = 0f;
                y = 0f;
                return;
            }

            Vector2 axis = Input.GetMoveAxis();
            x = axis.x;
            y = axis.y;
        }

        public static bool TryGetAimWorldPoint(float groundY, out float x, out float y, out float z)
        {
            if (Input != null && Input.TryGetAimWorldPoint(UnityEngine.Camera.main, groundY, out Vector3 pt))
            {
                x = pt.x;
                y = pt.y;
                z = pt.z;
                return true;
            }

            x = 0f;
            y = 0f;
            z = 0f;
            return false;
        }

        public static bool IsSprintHeld() => Input != null && Input.IsSprintHeld();
        public static bool IsInteractDown() => Input != null && Input.IsInteractDown();
        public static bool IsInteractHeld() => Input != null && Input.IsInteractHeld();

        public static bool BindMainCamera()
        {
            return Camera != null && Camera.BindMainCamera() != null;
        }

        /// <summary>
        /// 将俯视角相机跟随目标绑定至指定逻辑实体 ID 对应的视图 Transform。
        /// </summary>
        public static bool SetCameraFollowEntity(int entityId)
        {
            if (Camera == null || EntityViews == null)
            {
                return false;
            }

            Transform target = EntityViews.GetViewTransform(entityId);
            Camera.SetFollowTarget(target);
            return target != null;
        }

        public static void SetCameraOffset(float x, float y, float z)
        {
            Camera?.SetOffset(new Vector3(x, y, z));
        }

        public static void SetCameraSmoothness(float smoothness)
        {
            Camera?.SetFollowSmoothness(smoothness);
        }

        public static void SetCameraAimLookAhead(float x, float y, float z, float maxDistance)
        {
            Camera?.SetAimLookAhead(new Vector3(x, y, z), maxDistance);
        }

        public static void AddCameraShake(float intensity, float duration)
        {
            Camera?.AddShake(intensity, duration);
        }

        // --- 实体视图扁平接口（供 ECS MotorMoveSystem 与 ViewSyncSystem 调用）---

        public static bool SpawnEntityView(int entityId, string prefabPath, float x, float y, float z, float yaw)
        {
            return EntityViews != null && EntityViews.SpawnView(entityId, prefabPath, new Vector3(x, y, z), yaw);
        }

        public static void DestroyEntityView(int entityId)
        {
            EntityViews?.DestroyView(entityId);
        }

        public static void ClearEntityViews()
        {
            EntityViews?.ClearAll();
        }

        public static bool MoveEntity(int entityId, float dx, float dz, float dt, out float newX, out float newY, out float newZ)
        {
            if (EntityViews != null)
            {
                return EntityViews.MoveEntity(entityId, dx, dz, dt, out newX, out newY, out newZ);
            }

            newX = 0f;
            newY = 0f;
            newZ = 0f;
            return false;
        }

        public static void SetEntityPosition(int entityId, float x, float y, float z)
        {
            EntityViews?.SetPosition(entityId, x, y, z);
        }

        public static void SetEntityYaw(int entityId, float yaw)
        {
            EntityViews?.SetYaw(entityId, yaw);
        }

        public static void SetEntityHighlight(int entityId, bool highlighted)
        {
            EntityViews?.SetHighlight(entityId, highlighted);
        }

        public static void SetEntityVisualState(int entityId, string stateName)
        {
            EntityViews?.SetVisualState(entityId, stateName);
        }

        // --- 对象池、特效、音效、UI 与场景管理 ---

        public static GameObject SpawnFromPool(string assetPath, float x, float y, float z)
        {
            return Pool?.Spawn(assetPath, new Vector3(x, y, z), Quaternion.identity);
        }

        public static void DespawnToPool(string assetPath, GameObject instance)
        {
            Pool?.Despawn(assetPath, instance);
        }

        public static GameObject PlayVfx(string assetPath, float x, float y, float z, float duration)
        {
            return Vfx?.Play(assetPath, new Vector3(x, y, z), Quaternion.identity, duration);
        }

        public static void PlaySfxAt(string assetPath, float x, float y, float z, float volume)
        {
            Audio?.PlaySfxAtPoint(assetPath, new Vector3(x, y, z), volume);
        }

        public static RectTransform GetUILayerRoot(string layerName)
        {
            return UIRoot?.GetLayerRoot(layerName);
        }

        /// <summary>
        /// 判断 Unity 原生对象是否仍存活，避免退出运行期访问已销毁对象触发 MissingReferenceException。
        /// </summary>
        public static bool IsUnityObjectAlive(UnityEngine.Object obj)
        {
            return obj != null;
        }

        public static string GetActiveSceneName()
        {
            return SceneManager.GetActiveScene().name;
        }

        public static void LoadScene(string sceneName)
        {
            if (!string.IsNullOrWhiteSpace(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
        }
    }
}
