
using System;
using System.IO;
using FileCheckTool.Config;
namespace FileCheckTool.Services
{
    public static class LoggingService
    {
        private static readonly object _sync = new object();
        public static void WriteLine(LoggingSettings settings, string line)
        {
            try
            {
                var now = DateTime.Now;
                var fileName = settings.FileNameFormat.Replace("{yyyyMMdd}", now.ToString("yyyyMMdd"));
                var dir = settings.RootPath; Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, System.IO.Path.ChangeExtension(fileName, ".log"));
                lock (_sync) { File.AppendAllText(path, line + Environment.NewLine); }
            }
            catch { }
        }
    }
}
