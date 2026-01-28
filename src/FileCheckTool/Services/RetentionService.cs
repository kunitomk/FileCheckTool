
using System;
using System.Collections.Generic;
using System.IO;

namespace FileCheckTool.Services
{
    public static class RetentionService
    {
        public static List<string> CleanupByDays(string rootPath, int keepDays)
        {
            var removed = new List<string>();
            if (!Directory.Exists(rootPath)) return removed;

            var cutoff = DateTime.Now.Date.AddDays(-keepDays);

            foreach (var yearDir in Directory.EnumerateDirectories(rootPath))
            {
                if (!int.TryParse(Path.GetFileName(yearDir), out var year)) continue;
                foreach (var monthDir in Directory.EnumerateDirectories(yearDir))
                {
                    if (!int.TryParse(Path.GetFileName(monthDir), out var month)) continue;
                    foreach (var dayDir in Directory.EnumerateDirectories(monthDir))
                    {
                        if (!int.TryParse(Path.GetFileName(dayDir), out var day)) continue;
                        DateTime date; try { date = new DateTime(year, month, day); } catch { continue; }
                        if (date <= cutoff)
                        {
                            foreach (var backupDir in Directory.EnumerateDirectories(dayDir))
                            {
                                try { Directory.Delete(backupDir, true); removed.Add(backupDir); } catch { }
                            }
                        }
                    }
                }
            }

            return removed;
        }
    }
}
