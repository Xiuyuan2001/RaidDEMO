using System;
using System.IO;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 统一管理游戏运行时路径，负责热更目录、首包目录、资源包目录与存档目录定位。
    /// </summary>
    public static class AppPaths
    {
        public const string LuaSubDirectory = "Lua";
        public const string BundleSubDirectory = "Bundles";
        public const string SaveSubDirectory = "Save";

        /// <summary>
        /// 热更 Lua 根目录（优先读取）。
        /// </summary>
        public static string HotfixLuaRoot => Path.Combine(Application.persistentDataPath, LuaSubDirectory);

        /// <summary>
        /// 首包 Lua 根目录（回退读取）。
        /// </summary>
        public static string StreamingLuaRoot => Path.Combine(Application.streamingAssetsPath, LuaSubDirectory);

        /// <summary>
        /// 热更 AssetBundle 根目录（优先读取）。
        /// </summary>
        public static string HotfixBundleRoot => Path.Combine(Application.persistentDataPath, BundleSubDirectory);

        /// <summary>
        /// 首包 AssetBundle 根目录（回退读取）。
        /// </summary>
        public static string StreamingBundleRoot => Path.Combine(Application.streamingAssetsPath, BundleSubDirectory);

        /// <summary>
        /// 本地持久化存档根目录。
        /// </summary>
        public static string SaveRoot => Path.Combine(Application.persistentDataPath, SaveSubDirectory);

        /// <summary>
        /// 将 Lua 模块名转换为相对路径，例如 "core.Class" 转为 "core/Class.lua"。
        /// </summary>
        public static string NormalizeLuaRelativePath(string moduleName)
        {
            if (string.IsNullOrWhiteSpace(moduleName))
            {
                return string.Empty;
            }

            string normalized = moduleName.Trim().Replace('\\', '/');
            if (normalized.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized.Substring(0, normalized.Length - 4);
            }

            normalized = normalized.Replace('.', '/');
            return normalized + ".lua";
        }
    }
}
