using System;
using System.Runtime.CompilerServices;
using Game.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using XLua;

namespace Game.Bridge
{
    /// <summary>
    /// 单一游戏入口与主循环驱动器：负责初始化引擎底座、LuaEnv、热更加载器，
    /// 并将 Unity 生命周期及场景加载完成回调统一分发给 Lua GameApp。
    /// </summary>
    public sealed class LuaBootstrap : MonoBehaviour
    {
        private LuaEnv _luaEnv;
        private Action<float> _luaUpdate;
        private Action<float> _luaFixedUpdate;
        private Action<float> _luaLateUpdate;
        private Action<string> _luaSceneLoaded;
        private bool _isShuttingDown;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            InitializeRuntime();
        }

        private void InitializeRuntime()
        {
            Debug.Log($"[LuaBootstrap] 热更目录: {AppPaths.HotfixLuaRoot}");
            Debug.Log($"[LuaBootstrap] 首包目录: {AppPaths.StreamingLuaRoot}");

            EngineFacade.Initialize();

            _luaEnv = new LuaEnv();
            _luaEnv.DoString("print('[xLua] DoString 冒烟成功，当前环境就绪')");
            _luaEnv.AddLoader(LuaHotfixLoader.Load);
            _luaEnv.DoString("require('boot')");

            // 从 Lua 全局绑定统一主循环与场景切换回调，避免业务分散挂载大量 MonoBehaviour
            _luaUpdate = _luaEnv.Global.Get<Action<float>>("OnGameUpdate");
            _luaFixedUpdate = _luaEnv.Global.Get<Action<float>>("OnGameFixedUpdate");
            _luaLateUpdate = _luaEnv.Global.Get<Action<float>>("OnGameLateUpdate");
            _luaSceneLoaded = _luaEnv.Global.Get<Action<string>>("OnGameSceneLoaded");

            SceneManager.sceneLoaded += HandleSceneLoaded;

            // 确保 SceneManager.sceneLoaded 已订阅后再触发主流程进入（防止 BootState 切换场景时错过回调）
            _luaEnv.DoString("if OnGameStart then OnGameStart() end");
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _luaSceneLoaded?.Invoke(scene.name);
        }

        private void Update()
        {
            if (_isShuttingDown)
            {
                return;
            }

            float dt = Time.deltaTime;
            EngineFacade.TickUpdate(dt);
            _luaUpdate?.Invoke(dt);
            _luaEnv?.Tick();
        }

        private void FixedUpdate()
        {
            if (_isShuttingDown)
            {
                return;
            }

            _luaFixedUpdate?.Invoke(Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            if (_isShuttingDown)
            {
                return;
            }

            float dt = Time.deltaTime;
            _luaLateUpdate?.Invoke(dt);
            EngineFacade.TickLateUpdate(dt);
        }

        /// <summary>
        /// 退出运行或停止 PlayMode 时优先执行 Lua 清理（此时场景与 DontDestroyOnLoad 对象尚未被 Unity 批量销毁）。
        /// </summary>
        private void OnApplicationQuit()
        {
            ShutdownRuntime();
        }

        private void OnDestroy()
        {
            ShutdownRuntime();
        }

        private void ShutdownRuntime()
        {
            if (_isShuttingDown)
            {
                return;
            }

            _isShuttingDown = true;
            SceneManager.sceneLoaded -= HandleSceneLoaded;

            if (_luaEnv != null)
            {
                try
                {
                    _luaEnv.DoString("if OnGameShutdown then OnGameShutdown() end");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[LuaBootstrap] Lua 关闭回调异常: {ex.Message}");
                }
            }

            // 通过独立 NoInlining 方法清空并回收委托引用，避免当前栈帧残留引用阻塞 LuaEnv.Dispose
            ClearLuaDelegateFields();
            DisposeLuaEnvSafely();

            EngineFacade.Shutdown();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ClearLuaDelegateFields()
        {
            _luaUpdate = null;
            _luaFixedUpdate = null;
            _luaLateUpdate = null;
            _luaSceneLoaded = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DisposeLuaEnvSafely()
        {
            if (_luaEnv == null)
            {
                return;
            }

            _luaEnv.FullGc();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            _luaEnv.Tick();
            _luaEnv.Dispose();
            _luaEnv = null;
        }

        /// <summary>
        /// 供编辑器批处理冒烟验证调用，验证 DoString、自定义加载器与 boot 入口。
        /// </summary>
        public static void RunSmokeTest()
        {
            Debug.Log($"[LuaSmokeTest] 热更目录: {AppPaths.HotfixLuaRoot}");
            Debug.Log($"[LuaSmokeTest] 首包目录: {AppPaths.StreamingLuaRoot}");

            EngineFacade.Initialize();
            try
            {
                using (var env = new LuaEnv())
                {
                    env.DoString("print('[xLua] 编辑器 DoString 冒烟成功')");
                    env.AddLoader(LuaHotfixLoader.Load);
                    env.DoString("require('boot')");

                    // 静态验证中直接通过 Lua 侧调用生命周期，避免产生待 GC 的 C# DelegateBridge 阻塞 Dispose
                    env.DoString("if OnGameUpdate then OnGameUpdate(0.016) end");
                    env.DoString("if OnGameFixedUpdate then OnGameFixedUpdate(0.02) end");
                    env.DoString("if OnGameLateUpdate then OnGameLateUpdate(0.016) end");
                    env.DoString("if OnGameShutdown then OnGameShutdown() end");
                }
            }
            finally
            {
                EngineFacade.Shutdown();
            }

            Debug.Log("[LuaSmokeTest] 冒烟验证执行完成");
        }

        /// <summary>
        /// 供编辑器批处理或菜单执行第一层基础框架全量自测脚本。
        /// </summary>
        public static void RunFrameworkVerification()
        {
            Debug.Log("[FrameworkVerify] 开始执行第一层基础框架全量验收测试");
            EngineFacade.Initialize();
            try
            {
                using (var env = new LuaEnv())
                {
                    env.AddLoader(LuaHotfixLoader.Load);
                    env.DoString("require('boot')");
                    env.DoString("require('tests.framework_smoke').RunAll()");
                    env.DoString("if OnGameShutdown then OnGameShutdown() end");
                }
            }
            finally
            {
                EngineFacade.Shutdown();
            }

            Debug.Log("[FrameworkVerify] 第一层基础框架全量验收测试通过");
        }

        /// <summary>
        /// 供编辑器批处理或菜单执行第二层纯 ECS 移动与交互玩法自测脚本。
        /// </summary>
        public static void RunLayer2GameplayVerification()
        {
            Debug.Log("[Layer2Verify] 开始执行第二层 ECS 移动与交互玩法验收测试");
            EngineFacade.Initialize();
            try
            {
                using (var env = new LuaEnv())
                {
                    env.AddLoader(LuaHotfixLoader.Load);
                    env.DoString("require('boot')");
                    env.DoString("require('tests.ecs_gameplay_smoke').RunAll()");
                    env.DoString("if OnGameShutdown then OnGameShutdown() end");
                }
            }
            finally
            {
                EngineFacade.Shutdown();
            }

            Debug.Log("[Layer2Verify] 第二层 ECS 移动与交互玩法验收测试通过");
        }
    }
}
