using System.IO;
using Game.Core;
using UnityEngine;

namespace Game.Bridge
{
    /// <summary>
    /// xLua 自定义加载器：优先从 persistentDataPath/Lua 加载热更脚本，不存在时回退至 StreamingAssets/Lua。
    /// </summary>
    public static class LuaHotfixLoader
    {
        public static byte[] Load(ref string filepath)
        {
            string relativePath = AppPaths.NormalizeLuaRelativePath(filepath);
            if (string.IsNullOrEmpty(relativePath))
            {
                return null;
            }

            // 1. 优先检查热更目录 persistentDataPath/Lua
            string hotfixPath = Path.Combine(AppPaths.HotfixLuaRoot, relativePath);
            if (File.Exists(hotfixPath))
            {
                Debug.Log($"[LuaLoader] 从热更目录加载: {hotfixPath}");
                filepath = hotfixPath;
                return File.ReadAllBytes(hotfixPath);
            }

            // 2. 回退检查首包目录 StreamingAssets/Lua
            string streamingPath = Path.Combine(AppPaths.StreamingLuaRoot, relativePath);
            if (File.Exists(streamingPath))
            {
                Debug.Log($"[LuaLoader] 从首包目录加载: {streamingPath}");
                filepath = streamingPath;
                return File.ReadAllBytes(streamingPath);
            }

            // 返回 null 交给 xLua 内置加载器继续尝试（如 Resources/xlua）
            return null;
        }
    }
}
