using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CSObjectWrapEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// 命令行双平台出包脚本，严格支持 macOS (arm64, IL2CPP) 与 Windows (x86_64, IL2CPP)。
    /// </summary>
    public static class BuildScript
    {
        private const string DefaultBootScene = "Assets/Scenes/Boot.unity";
        private const string MacOutputPath = "Builds/macOS/ExtractionShooter.app";
        private const string WinOutputPath = "Builds/Windows/ExtractionShooter.exe";

        /// <summary>
        /// 命令行入口：生成 xLua 适配代码（建议在 IL2CPP 出包前单独执行一次以触发脚本重编译）。
        /// </summary>
        [MenuItem("Game/Build/Generate XLua Code")]
        public static void GenerateXLuaCode()
        {
            Debug.Log("[BuildScript] 开始生成 xLua 适配代码");
            Generator.ClearAll();
            Generator.GenAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[BuildScript] xLua 适配代码生成完成");
        }

        /// <summary>
        /// 命令行入口：构建 macOS Apple Silicon (arm64) 单架构 IL2CPP 客户端。
        /// </summary>
        public static void BuildMacOS()
        {
            Debug.Log($"[BuildScript] 开始构建 macOS (arm64, IL2CPP) -> {MacOutputPath}");

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX))
            {
                FailAndExit("[BuildScript] 切换构建目标到 StandaloneOSX 失败");
            }

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);
            ConfigureMacOSArm64Only();

            // 兼容 macOS 15+/27 SDK 下 Unity 2023.1 内置旧版 zlib zutil.h 将 fdopen 宏定义为 NULL 导致的编译错误
            PlayerSettings.SetAdditionalIl2CppArgs("--compiler-flags=\"-Dfdopen=fdopen\"");

            RunBuild(BuildTarget.StandaloneOSX, MacOutputPath, BuildOptions.None);
        }

        /// <summary>
        /// 命令行入口：构建 Windows x86_64 IL2CPP 客户端（需在安装有 Windows Build Support IL2CPP 的 Windows 宿主机上执行）。
        /// </summary>
        public static void BuildWindows()
        {
            Debug.Log($"[BuildScript] 开始构建 Windows (x86_64, IL2CPP) -> {WinOutputPath}");

            if (Application.platform == RuntimePlatform.OSXEditor)
            {
                FailAndExit("[BuildScript] 当前为 macOS 编辑器：Unity 2023.1 在 macOS 上不提供 Windows Build Support (IL2CPP) 模块，无法交叉编译 Windows IL2CPP，请在 Windows 宿主机或 Windows CI 上执行本入口。");
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            {
                FailAndExit("[BuildScript] 切换构建目标到 StandaloneWindows64 失败（请确认已安装 Windows Build Support (IL2CPP)）");
            }

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetAdditionalIl2CppArgs(string.Empty);
            RunBuild(BuildTarget.StandaloneWindows64, WinOutputPath, BuildOptions.None);
        }

        /// <summary>
        /// 命令行入口：顺序构建 macOS 与 Windows 双平台 IL2CPP 包。
        /// </summary>
        public static void BuildAll()
        {
            BuildMacOS();
            BuildWindows();
        }

        private static void ConfigureMacOSArm64Only()
        {
            // 通过反射设置 UnityEditor.OSXStandalone.UserBuildSettings.architecture = OSArchitecture.ARM64，
            // 避免在非 macOS 编辑器上硬引用 OSXStandalone 扩展程序集。
            bool applied = false;
            try
            {
                Type userBuildSettingsType = AppDomain.CurrentDomain
                    .GetAssemblies()
                    .Select(a => a.GetType("UnityEditor.OSXStandalone.UserBuildSettings", false))
                    .FirstOrDefault(t => t != null);

                if (userBuildSettingsType != null)
                {
                    PropertyInfo archProp = userBuildSettingsType.GetProperty("architecture", BindingFlags.Public | BindingFlags.Static);
                    if (archProp != null && archProp.CanWrite)
                    {
                        object arm64Value = Enum.Parse(archProp.PropertyType, "ARM64", true);
                        archProp.SetValue(null, arm64Value);
                        applied = true;
                        Debug.Log($"[BuildScript] 已设置 macOS 架构为单架构 Apple Silicon: {archProp.GetValue(null)}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[BuildScript] 通过 UserBuildSettings 设置 ARM64 架构时出现异常: {ex.Message}");
            }

            // 同步写入平台设置键，确保 batchmode 下生效
            EditorUserBuildSettings.SetPlatformSettings("OSXUniversal", "Architecture", "ARM64");
            EditorUserBuildSettings.SetPlatformSettings("OSXStandalone", "Architecture", "ARM64");

            if (!applied)
            {
                Debug.Log("[BuildScript] 已通过 EditorUserBuildSettings.SetPlatformSettings 写入 macOS ARM64 架构配置");
            }
        }

        private static void RunBuild(BuildTarget target, string outputPath, BuildOptions options)
        {
            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                FailAndExit("[BuildScript] 未找到任何可打包的场景");
            }

            string parentDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(parentDir) && !Directory.Exists(parentDir))
            {
                Directory.CreateDirectory(parentDir);
            }

            var buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = target,
                targetGroup = BuildTargetGroup.Standalone,
                options = options
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            Debug.Log($"[BuildScript] 构建结束 | 目标: {target} | 结果: {summary.result} | 耗时: {summary.totalTime.TotalSeconds:F1}s | 大小: {summary.totalSize} bytes | 产物: {Path.GetFullPath(outputPath)}");

            if (summary.result != BuildResult.Succeeded)
            {
                FailAndExit($"[BuildScript] 构建失败: {target} -> {summary.result}（错误数: {summary.totalErrors}）");
            }
        }

        private static string[] GetEnabledScenes()
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length > 0)
            {
                return scenes;
            }

            if (File.Exists(DefaultBootScene))
            {
                return new[] { DefaultBootScene };
            }

            return Array.Empty<string>();
        }

        private static void FailAndExit(string message)
        {
            Debug.LogError(message);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
            else
            {
                throw new BuildFailedException(message);
            }
        }
    }
}
