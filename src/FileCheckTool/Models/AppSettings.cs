
namespace FileCheckTool.Config
{
    public class AppSettings { public UISettings? UI { get; set; } public LoggingSettings? Logging { get; set; } }
    public class UISettings { public string? DefaultProfile { get; set; } }
    public class LoggingSettings
    {
        public string RootPath { get; set; } = "C:/SERVER/LOG";
        public string FileNameFormat { get; set; } = "FolderCheckLogs_{yyyyMMdd}.log";
        public string MinLevel { get; set; } = "Information";
        public bool ConsoleEcho { get; set; } = true;
    }
}
