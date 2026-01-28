
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileCheckTool.Config;
using FileCheckTool.Helpers;

namespace FileCheckTool.Services
{
    public record ResolvedItem(string FilePath, string? ProfileKey);
    public static class ProfileRouter
    {
        public static List<ResolvedItem> ResolveProfilesForFiles(ProfilesConfig cfg, IEnumerable<string> files)
        {
            var result = new List<ResolvedItem>();
            var ordered = cfg.Profiles.OrderBy(p => p.Value.Priority).ToList();
            foreach (var file in files)
            {
                var name = Path.GetFileName(file); string? matched = null;
                foreach (var kv in ordered)
                {
                    var prof = kv.Value;
                    if (prof.Selector.Mode.Equals("Patterns", StringComparison.OrdinalIgnoreCase))
                    {
                        if (prof.Selector.Patterns.Any(p => PatternMatcher.IsMatch(name, p, prof.Selector.CaseSensitive))) { matched = kv.Key; break; }
                    }
                    else if (prof.Selector.Mode.Equals("FileNames", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmp = prof.Selector.CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
                        if (prof.Selector.FileNames.Any(fn => string.Equals(fn, name, cmp))) { matched = kv.Key; break; }
                    }
                }
                result.Add(new ResolvedItem(file, matched));
            }
            return result;
        }
    }
}
