
using FolderDropFileTool.Config;
using System.Collections.Generic;

namespace FolderDropFileTool.Services
{
    public static class DefaultProfiles
    {
        // セットA：CSV + PDF
        public static ProfilesConfig SALEScsv(LoggingSettings logging)
        {
            var cfg = new ProfilesConfig { UI = new UISettings { DefaultProfile = "CSVProfile" }, Logging = logging };
            cfg.Profiles["CSVProfile"] = new Profile
            {
                DisplayName = "CSV（DATA直下へ上書き）",
                Priority = 10,
                Selector = new SelectorSettings { Mode = "Patterns", Patterns = new List<string> { "*.csv" }, CaseSensitive = false },
                Validation = new ValidationSettings { RequiredFiles = new List<string>(), CaseSensitive = false },
                Output = new OutputSettings { RootPath = @"C:\SERVER\DATA", PathFormat = @"{Root}\{Name}", NameFormat = "{FileName}", Overwrite = true },
                OutputCleanup = new OutputCleanupSettings { Enabled = true, Patterns = new List<string> { "*.csv" }, IncludeSubdirectories = false },
                Backup = new BackupSettings { RootPath = @"C:\SERVER\BKUP", PathFormat = @"{Root}\{yyyy}\{MM}\{dd}\{Name}", NameFormat = "{FileName}", Overwrite = false },
                Retention = new RetentionSettings { Mode = "Days", KeepDays = 90 },
                Manifest = new ManifestSettings { Enabled = true, OutputRoot = @"C:\SERVER\TMP", FileNameFormat = "{yyyyMMdd_HHmmss}_manifest.log" }
            };
            cfg.Profiles["PDFProfile"] = new Profile
            {
                DisplayName = "PDF",
                Priority = 20,
                Selector = new SelectorSettings { Mode = "Patterns", Patterns = new List<string> { "*.pdf" }, CaseSensitive = false },
                Output = new OutputSettings { RootPath = @"C:\SERVER\DATA", PathFormat = @"{Root}\pdf\{Name}", NameFormat = "{FileName}", Overwrite = true },
                OutputCleanup = new OutputCleanupSettings { Enabled = true, Patterns = new List<string> { "*.pdf" }, IncludeSubdirectories = false },
                Backup = new BackupSettings { RootPath = @"C:\SERVER\BKUP", PathFormat = @"{Root}\{yyyy}\{MM}\{dd}\{Name}", NameFormat = "{FileName}", Overwrite = false },
                Retention = new RetentionSettings { Mode = "Days", KeepDays = 90 },
                Manifest = new ManifestSettings { Enabled = true, OutputRoot = @"C:\SERVER\TMP", FileNameFormat = "{yyyyMMdd_HHmmss}_manifest.log" }
            };
            return cfg;
        }

        // セットB：Images（PNG/JPEG）
        public static ProfilesConfig KINTAIcsv(LoggingSettings logging)
        {
            var cfg = new ProfilesConfig { UI = new UISettings { DefaultProfile = "Png" }, Logging = logging };
            cfg.Profiles["Png"] = new Profile
            {
                DisplayName = "PNG",
                Priority = 10,
                Selector = new SelectorSettings { Mode = "Patterns", Patterns = new List<string> { "*.png" }, CaseSensitive = false },
                Output = new OutputSettings { RootPath = @"C:\SERVER\DATA", PathFormat = @"{Root}\img\{Name}", NameFormat = "{FileName}", Overwrite = true },
                OutputCleanup = new OutputCleanupSettings { Enabled = true, Patterns = new List<string> { "*.png" }, IncludeSubdirectories = false },
                Backup = new BackupSettings { RootPath = @"C:\SERVER\BKUP", PathFormat = @"{Root}\{yyyy}\{MM}\{dd}\{Name}", NameFormat = "{FileName}", Overwrite = false },
                Retention = new RetentionSettings { Mode = "Days", KeepDays = 90 }
            };
            cfg.Profiles["Jpeg"] = new Profile
            {
                DisplayName = "JPEG",
                Priority = 20,
                Selector = new SelectorSettings { Mode = "Patterns", Patterns = new List<string> { "*.jpg", "*.jpeg" }, CaseSensitive = false },
                Output = new OutputSettings { RootPath = @"C:\SERVER\DATA", PathFormat = @"{Root}\img\{Name}", NameFormat = "{FileName}", Overwrite = true },
                OutputCleanup = new OutputCleanupSettings { Enabled = true, Patterns = new List<string> { "*.jpg", "*.jpeg" }, IncludeSubdirectories = false },
                Backup = new BackupSettings { RootPath = @"C:\SERVER\BKUP", PathFormat = @"{Root}\{yyyy}\{MM}\{dd}\{Name}", NameFormat = "{FileName}", Overwrite = false },
                Retention = new RetentionSettings { Mode = "Days", KeepDays = 90 }
            };
            return cfg;
        }
    }
}
