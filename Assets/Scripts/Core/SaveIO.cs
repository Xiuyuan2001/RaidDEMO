using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// 本地存档文件原子读写工具，防止异常退出导致存档损坏。
    /// </summary>
    public static class SaveIO
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        /// <summary>
        /// 将文本内容原子写入存档目录下的相对路径。
        /// </summary>
        public static bool WriteTextAtomic(string relativeFile, string content)
        {
            string fullPath = ResolveSafeSavePath(relativeFile);
            if (string.IsNullOrEmpty(fullPath))
            {
                return false;
            }

            try
            {
                string dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string tempPath = fullPath + ".tmp";
                File.WriteAllText(tempPath, content ?? string.Empty, Utf8NoBom);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }

                File.Move(tempPath, fullPath);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveIO] 写入存档失败: {relativeFile} -> {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 读取存档文本，不存在时返回 null。
        /// </summary>
        public static string ReadText(string relativeFile)
        {
            string fullPath = ResolveSafeSavePath(relativeFile);
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath))
            {
                return null;
            }

            try
            {
                return File.ReadAllText(fullPath, Utf8NoBom);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveIO] 读取存档失败: {relativeFile} -> {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 判断存档文件是否存在。
        /// </summary>
        public static bool Exists(string relativeFile)
        {
            string fullPath = ResolveSafeSavePath(relativeFile);
            return !string.IsNullOrEmpty(fullPath) && File.Exists(fullPath);
        }

        /// <summary>
        /// 删除指定存档文件。
        /// </summary>
        public static bool Delete(string relativeFile)
        {
            string fullPath = ResolveSafeSavePath(relativeFile);
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath))
            {
                return false;
            }

            try
            {
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveIO] 删除存档失败: {relativeFile} -> {ex.Message}");
                return false;
            }
        }

        private static string ResolveSafeSavePath(string relativeFile)
        {
            if (string.IsNullOrWhiteSpace(relativeFile))
            {
                return null;
            }

            string clean = relativeFile.Trim().Replace('\\', '/').TrimStart('/');
            if (clean.Contains(".."))
            {
                Debug.LogError($"[SaveIO] 拒绝越权存档路径: {relativeFile}");
                return null;
            }

            string rootFull = Path.GetFullPath(AppPaths.SaveRoot);
            string targetFull = Path.GetFullPath(Path.Combine(rootFull, clean));
            if (!targetFull.StartsWith(rootFull, StringComparison.Ordinal))
            {
                Debug.LogError($"[SaveIO] 目标路径超出存档根目录: {relativeFile}");
                return null;
            }

            return targetFull;
        }
    }
}
