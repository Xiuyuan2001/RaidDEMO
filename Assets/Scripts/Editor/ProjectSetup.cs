using System.IO;
using Game.Bridge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game.Editor
{
    /// <summary>
    /// 工程初始化与编辑器内 Lua 冒烟验证工具。
    /// </summary>
    public static class ProjectSetup
    {
        private const string SettingsDir = "Assets/Settings";
        private const string ScenesDir = "Assets/Scenes";
        private const string BootScenePath = "Assets/Scenes/Boot.unity";
        private const string UrpAssetPath = "Assets/Settings/URP-PipelineAsset.asset";
        private const string UrpRendererPath = "Assets/Settings/URP-Renderer.asset";

        /// <summary>
        /// 命令行初始化 URP 管线资产、启动场景与基础 PlayerSettings。
        /// </summary>
        public static void SetupProject()
        {
            Debug.Log("[ProjectSetup] 开始初始化 URP 与启动场景");

            EnsureDirectory(SettingsDir);
            EnsureDirectory(ScenesDir);

            // 创建并绑定 URP 管线资产
            UniversalRenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (urpAsset == null)
            {
                var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, UrpRendererPath);

                urpAsset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
                AssetDatabase.SaveAssets();
                Debug.Log($"[ProjectSetup] 已创建 URP 资产: {UrpAssetPath}");
            }

            GraphicsSettings.defaultRenderPipeline = urpAsset;
            QualitySettings.renderPipeline = urpAsset;

            // 配置基础应用信息，便于确定 persistentDataPath 路径
            PlayerSettings.companyName = "ExtractionDemo";
            PlayerSettings.productName = "ExtractionShooter";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.runInBackground = true;

            // 创建最小启动场景 Boot.unity
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            var cam = cameraGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.14f, 0.18f, 1f);
            cameraGo.transform.position = new Vector3(0f, 10f, -10f);
            cameraGo.transform.LookAt(Vector3.zero);

            var bootstrapGo = new GameObject("LuaBootstrap");
            bootstrapGo.AddComponent<LuaBootstrap>();

            EditorSceneManager.SaveScene(scene, BootScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[ProjectSetup] 启动场景与 BuildSettings 配置完成: {BootScenePath}");
        }

        /// <summary>
        /// 编辑器命令行冒烟验证 xLua DoString 与自定义热更加载器。
        /// </summary>
        [MenuItem("Game/Verify/Lua Smoke Test")]
        public static void VerifyLuaInEditor()
        {
            Debug.Log("[ProjectSetup] 开始执行编辑器内 xLua 冒烟验证");
            LuaBootstrap.RunSmokeTest();
            Debug.Log("[ProjectSetup] 编辑器内 xLua 冒烟验证通过");
        }

        /// <summary>
        /// 编辑器命令行执行第一层基础框架全量验收测试。
        /// </summary>
        [MenuItem("Game/Verify/Layer1 Framework Smoke")]
        public static void VerifyFrameworkInEditor()
        {
            Debug.Log("[ProjectSetup] 开始执行编辑器内第一层框架验收");
            LuaBootstrap.RunFrameworkVerification();
            Debug.Log("[ProjectSetup] 编辑器内第一层框架验收通过");
        }

        /// <summary>
        /// 编辑器命令行执行第二层纯 ECS 移动与交互玩法验收测试。
        /// </summary>
        [MenuItem("Game/Verify/Layer2 ECS Gameplay Smoke")]
        public static void VerifyLayer2GameplayInEditor()
        {
            Debug.Log("[ProjectSetup] 开始执行编辑器内第二层 ECS 玩法验收");
            LuaBootstrap.RunLayer2GameplayVerification();
            Debug.Log("[ProjectSetup] 编辑器内第二层 ECS 玩法验收通过");
        }

        /// <summary>
        /// 一键串联执行全部自动化验收测试。
        /// </summary>
        [MenuItem("Game/Verify/Run All Smokes")]
        public static void VerifyAllInEditor()
        {
            VerifyFrameworkInEditor();
            VerifyLayer2GameplayInEditor();
        }

        private static void EnsureDirectory(string assetPath)
        {
            if (!Directory.Exists(assetPath))
            {
                Directory.CreateDirectory(assetPath);
            }
        }
    }
}
