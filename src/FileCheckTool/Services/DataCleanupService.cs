
using System;
using System.Collections.Generic;
using System.IO;
using FileCheckTool.Config;

namespace FileCheckTool.Services
{
    public class CleanupSummary { public int Deleted { get; set; } public int Failed { get; set; } public List<string> Errors { get; set; } = new(); }

    public static class DataCleanupService
    {
        public static CleanupSummary CleanDirectory(string targetDir, OutputCleanupSettings settings)
        {
            var result = new CleanupSummary();
            if (!Directory.Exists(targetDir)) return result;

            var option = settings.IncludeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var patterns = settings.Patterns?.Count > 0 ? settings.Patterns : new List<string> { "*.*" };

            foreach (var pattern in patterns)
            {
                IEnumerable<string> files = Array.Empty<string>();
                try { files = Directory.EnumerateFiles(targetDir, pattern, option); }
                catch (Exception ex) { result.Errors.Add(ex.Message); continue; }

                foreach (var f in files)
                {
                    try { File.Delete(f); result.Deleted++; }
                    catch (Exception ex) { result.Failed++; result.Errors.Add($"{f}: {ex.Message}"); }
                }
            }
            return result;
        }
    }
}
