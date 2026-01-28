
using System;
using System.IO;
using FileCheckTool.Config;
using FileCheckTool.Helpers;

namespace FileCheckTool.Services
{
    public static class OutputService
    {
        public static (string DestPath, bool Overwritten) CopySingleFile(string srcFile, OutputSettings outSet, DateTime ts)
        {
            Directory.CreateDirectory(outSet.RootPath);
            var baseName = Path.GetFileNameWithoutExtension(srcFile);
            var ext = Path.GetExtension(srcFile);
            var name = (outSet.NameFormat ?? "{FileName}")
                .Replace("{FileName}", baseName + ext)
                .Replace("{BaseName}", baseName)
                .Replace("{Ext}", ext)
                .Replace("{yyyyMMdd}", ts.ToString("yyyyMMdd"))
                .Replace("{yyyyMMdd_HHmmss}", ts.ToString("yyyyMMdd_HHmmss"));

            var destPath = PathHelper.ReplaceTokens(outSet.PathFormat, ts, outSet.RootPath, name);
            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);

            bool overwritten = false;
            var finalPath = destPath;
            if (!outSet.Overwrite && File.Exists(finalPath))
            {
                finalPath = PathHelper.EnsureUniqueFile(finalPath);
            }
            else if (outSet.Overwrite && File.Exists(finalPath))
            {
                overwritten = true;
            }

            File.Copy(srcFile, finalPath, overwrite: outSet.Overwrite);
            return (finalPath, overwritten);
        }

        public static (string DestPath, bool Overwritten) CopySingleFile(string srcFile, BackupSettings outSet, DateTime ts)
        {
            Directory.CreateDirectory(outSet.RootPath);
            var baseName = Path.GetFileNameWithoutExtension(srcFile);
            var ext = Path.GetExtension(srcFile);
            var name = (outSet.NameFormat ?? "{FileName}")
                .Replace("{FileName}", baseName + ext)
                .Replace("{BaseName}", baseName)
                .Replace("{Ext}", ext)
                .Replace("{yyyyMMdd}", ts.ToString("yyyyMMdd"))
                .Replace("{yyyyMMdd_HHmmss}", ts.ToString("yyyyMMdd_HHmmss"));

            var destPath = PathHelper.ReplaceTokens(outSet.PathFormat, ts, outSet.RootPath, name);
            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);

            bool overwritten = false;
            var finalPath = destPath;
            if (!outSet.Overwrite && File.Exists(finalPath))
            {
                finalPath = PathHelper.EnsureUniqueFile(finalPath);
            }
            else if (outSet.Overwrite && File.Exists(finalPath))
            {
                overwritten = true;
            }

            File.Copy(srcFile, finalPath, overwrite: outSet.Overwrite);
            return (finalPath, overwritten);
        }

        public static string ResolveTargetDirectory(OutputSettings outSet, DateTime ts)
        {
            var placeholder = "__NAME__";
            var full = PathHelper.ReplaceTokens(outSet.PathFormat, ts, outSet.RootPath, placeholder);
            var dir = Path.GetDirectoryName(full)!;
            Directory.CreateDirectory(dir);
            return dir;
        }
    }
}
