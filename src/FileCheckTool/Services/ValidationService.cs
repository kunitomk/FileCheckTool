
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileCheckTool.Config;
namespace FileCheckTool.Services
{
    public static class ValidationService
    {
        public static (bool ok, string reason) CheckSingleFile(string filePath, ValidationSettings settings)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return (false, "ファイルが存在しません");

            var allowed = settings.RequiredFiles ?? new List<string>();
            if (allowed.Count > 0)
            {
                var name = Path.GetFileName(filePath);
                var cmp = settings.CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
                if (!allowed.Any(x => string.Equals(x, name, cmp)))
                    return (false, $"許可されたファイル名ではありません（許可: {string.Join(", ", allowed)}）");
            }
            if (new FileInfo(filePath).Length == 0) return (false, "0バイトファイルは不可");
            return (true, "");
        }
    }
}
