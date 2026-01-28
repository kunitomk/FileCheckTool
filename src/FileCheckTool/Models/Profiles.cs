
using System.Collections.Generic;

namespace FileCheckTool.Config
{
    public class ProfilesConfig
    {
        public UISettings? UI { get; set; }
        public Dictionary<string, Profile> Profiles { get; set; } = new();
        public LoggingSettings? Logging { get; set; }
    }

    public class Profile
    {
        public string? DisplayName { get; set; }
        public SelectorSettings Selector { get; set; } = new();
        public ValidationSettings Validation { get; set; } = new();
        public OutputSettings Output { get; set; } = new();
        public OutputCleanupSettings OutputCleanup { get; set; } = new();
        public BackupSettings Backup { get; set; } = new();
        public RetentionSettings Retention { get; set; } = new();
        public ManifestSettings? Manifest { get; set; }
        public int Priority { get; set; } = 100;
    }

    public class SelectorSettings
    {
        public string Mode { get; set; } = "Patterns"; // "Patterns" | "FileNames"
        public List<string> Patterns { get; set; } = new();
        public List<string> FileNames { get; set; } = new();
        public bool CaseSensitive { get; set; } = false;
    }

    public class ValidationSettings
    {
        public List<string> RequiredFiles { get; set; } = new();
        public bool CaseSensitive { get; set; } = false;
        public bool AllowSubfolders { get; set; } = false;
    }

    public class RetrySettings { public int Count { get; set; } = 3; public int BackoffMs { get; set; } = 1500; }

    public class OutputSettings
    {
        public string RootPath { get; set; } = "C:/SERVER/DATA";
        public string PathFormat { get; set; } = @"{Root}\{Name}";
        public string NameFormat { get; set; } = "{FileName}";
        public bool Overwrite { get; set; } = true;
    }

    public class OutputCleanupSettings
    {
        public bool Enabled { get; set; } = true;
        public List<string> Patterns { get; set; } = new() { "*.*" };
        public bool IncludeSubdirectories { get; set; } = false;
    }

    public class BackupSettings
    {
        public string RootPath { get; set; } = "C:/SERVER/BKUP";
        public string FolderNameFormat { get; set; } = "{OriginalName}_{yyyyMMdd_HHmmss}";
        public string PathFormat { get; set; } = @"{Root}\{yyyy}\{MM}\{dd}\{Name}";
        public List<string> ExcludePatterns { get; set; } = new();
        public RetrySettings Retry { get; set; } = new();
        public string NameFormat { get; set; } = "{FileName}";
        public bool Overwrite { get; set; } = false;
    }

    public class RetentionSettings { public string Mode { get; set; } = "Days"; public int KeepDays { get; set; } = 90; }
    public class ManifestSettings { public bool Enabled { get; set; } = true; public string OutputRoot { get; set; } = "C:/SERVER/TMP"; public string FileNameFormat { get; set; } = "{yyyyMMdd_HHmmss}_manifest.log"; }
}
