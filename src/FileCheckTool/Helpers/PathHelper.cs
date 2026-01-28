
using System;
using System.IO;
namespace FileCheckTool.Helpers
{
    public static class PathHelper
    {
        public static string EnsureUniqueFile(string basePath)
        {
            string path = basePath; int i = 2;
            var dir = Path.GetDirectoryName(basePath)!;
            var name = Path.GetFileNameWithoutExtension(basePath);
            var ext = Path.GetExtension(basePath);
            while (File.Exists(path)) { path = Path.Combine(dir, $"{name}-{i}{ext}"); i++; }
            return path;
        }
        public static string ReplaceTokens(string format, DateTime ts, string root, string name)
        {
            return format
                .Replace("{Root}", root)
                .Replace("{Name}", name)
                .Replace("{yyyy}", ts.ToString("yyyy"))
                .Replace("{MM}", ts.ToString("MM"))
                .Replace("{dd}", ts.ToString("dd"));
        }
    }
}
