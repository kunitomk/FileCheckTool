
using System;
using System.IO;
using FileCheckTool.Config;

namespace FileCheckTool.Services
{
    public static class ManifestService
    {
        public static string CreateEmptyManifest(ManifestSettings settings, DateTime ts)
        {
            Directory.CreateDirectory(settings.OutputRoot);
            var fileName = settings.FileNameFormat;
            if (string.IsNullOrWhiteSpace(fileName)) fileName = "{yyyyMMdd_HHmmss}_manifest.log";
            fileName = fileName
                .Replace("{yyyyMMdd}", ts.ToString("yyyyMMdd"))
                .Replace("{yyyyMMdd_HHmmss}", ts.ToString("yyyyMMdd_HHmmss"));
            if (Path.GetExtension(fileName) == string.Empty) fileName += ".log";
            var path = Path.Combine(settings.OutputRoot, fileName);
            File.WriteAllText(path, string.Empty);
            return path;
        }
    }
}
