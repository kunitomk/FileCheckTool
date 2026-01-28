
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Win32;
using Wpf = System.Windows;
using FileCheckTool.Services;

namespace FolderDropFileTool.Views
{
    public partial class MainWindow : Wpf.Window
    {
        private Config.ProfilesConfig? _profiles;            // 現在の内蔵プロファイルセット
        private Config.LoggingSettings _logging = new() { RootPath = "C:/SERVER/LOG", FileNameFormat = "FolderCheckLogs_{yyyyMMdd}.log", MinLevel = "Information", ConsoleEcho = true };

        private readonly List<string> _selectedFiles = new();
        private readonly List<(string Display, Func<Config.LoggingSettings, Config.ProfilesConfig> Builder)> _builtinSets = new();

        public MainWindow()
        {
            InitializeComponent();
            Title = "ファイル検証・出力ツール (.NET 10) - 内蔵プロファイル切替";

            // 内蔵セットの登録（表示名 → ビルダー関数）
            _builtinSets.Add(("CSV + PDF", DefaultProfiles.SALEScsv));
            _builtinSets.Add(("Images (PNG/JPEG)", DefaultProfiles.KINTAIcsv));

            // D&D
            DropZone.PreviewDragOver += (s, e) => { if (e.Data.GetDataPresent(Wpf.DataFormats.FileDrop)) { e.Effects = Wpf.DragDropEffects.Copy; e.Handled = true; } };
            DropZone.Drop += (s, e) => { var paths = (string[])e.Data.GetData(Wpf.DataFormats.FileDrop); if (paths?.Length > 0) SetSelected(paths.Where(File.Exists)); };

            // 参照（複数）
            BrowseButton.Click += (s, e) => { var dlg = new OpenFileDialog { Title = "検証するファイルを選択", CheckFileExists = true, Multiselect = true }; if (dlg.ShowDialog() == true) SetSelected(dlg.FileNames); };

            // セット切替（右上）
            ProfileCombo.SelectionChanged += async (s, e) => await LoadSelectedBuiltinAsync();

            ValidateButton.Click += async (s, e) => await ValidateAsync();
            RunButton.Click += async (s, e) => await RunAsync();

            _ = LoadConfigsAsync();
        }

        private void SetSelected(IEnumerable<string> files)
        {
            _selectedFiles.Clear(); _selectedFiles.AddRange(files);
            RunButton.IsEnabled = false;
            LogInfo($"選択: {_selectedFiles.Count} 件");
        }

        private void LogInfo(string message) => AddLog("Information", message);
        private void LogWarn(string message) => AddLog("Warning", message);
        private void LogError(string message) => AddLog("Error", message);
        private void AddLog(string level, string message)
        {
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff zzz} [{level}] {message}";
            LogList.Items.Add(line); LogList.ScrollIntoView(line);
            try { LoggingService.WriteLine(_logging, line); } catch { }
        }

        private async Task LoadConfigsAsync()
        {
            try
            {
                // appsettings（Logging 既定の読み込みのみ）
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var appSettingsPath = Path.Combine(baseDir, "appsettings.json");
                if (File.Exists(appSettingsPath))
                {
                    var json = await File.ReadAllTextAsync(appSettingsPath, Encoding.UTF8);
                    var appCfg = JsonSerializer.Deserialize<Config.AppSettings>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (appCfg?.Logging != null) _logging = appCfg.Logging;
                }

                // 内蔵セットでコンボを埋める
                ProfileCombo.Items.Clear();
                foreach (var (display, _) in _builtinSets) ProfileCombo.Items.Add(display);
                if (ProfileCombo.Items.Count > 0) ProfileCombo.SelectedIndex = 0; // 選択変更でロードされる
                LogInfo($"設定読み込み完了（LogRoot={_logging.RootPath}）");
            }
            catch (Exception ex) { LogError($"設定読み込み失敗: {ex.Message}"); }
        }

        private async Task LoadSelectedBuiltinAsync()
        {
            try
            {
                var idx = ProfileCombo.SelectedIndex;
                if (idx < 0) { _profiles = null; return; }
                var builder = _builtinSets[idx].Builder;
                _profiles = builder(_logging);
                LogInfo($"内蔵プロファイル読込: {_builtinSets[idx].Display}");
            }
            catch (Exception ex) { LogError($"内蔵プロファイル読込失敗: {ex.Message}"); }
            await Task.CompletedTask;
        }

        private async Task ValidateAsync()
        {
            RunButton.IsEnabled = false;
            if (_selectedFiles.Count == 0 || _selectedFiles.Any(f => !File.Exists(f))) { LogWarn("ファイルを選択してください"); return; }
            if (_profiles == null) { LogWarn("プロファイルが未ロードです"); return; }

            var resolved = ProfileRouter.ResolveProfilesForFiles(_profiles, _selectedFiles);
            var unresolved = resolved.Where(x => x.ProfileKey == null).ToList();
            if (unresolved.Count > 0)
            {
                foreach (var u in unresolved) LogWarn($"マッチするプロファイルがありません: {Path.GetFileName(u.FilePath)}");
                return;
            }

            var allOk = true;
            foreach (var g in resolved.GroupBy(x => x.ProfileKey!))
            {
                var profile = _profiles.Profiles[g.Key];
                foreach (var f in g)
                {
                    var ok = await Task.Run(() => ValidationService.CheckSingleFile(f.FilePath, profile.Validation));
                    if (!ok.ok) { LogWarn($"検証NG: {Path.GetFileName(f.FilePath)} : {ok.reason}"); allOk = false; }
                }
            }
            if (allOk) { LogInfo("検証OK（全件）"); RunButton.IsEnabled = true; }
        }

        private async Task RunAsync()
        {
            RunButton.IsEnabled = false;
            if (_selectedFiles.Count == 0 || _selectedFiles.Any(f => !File.Exists(f))) { LogWarn("ファイルを選択してください"); return; }
            if (_profiles == null) { LogWarn("プロファイルが未ロードです"); return; }

            var ts = DateTime.Now;
            try
            {
                var anyProfile = _profiles.Profiles.Values.FirstOrDefault();
                if (anyProfile?.Manifest?.Enabled == true)
                {
                    var mpath = ManifestService.CreateEmptyManifest(anyProfile.Manifest, ts);
                    LogInfo($"空マニフェスト作成: {mpath}");
                }

                var resolved = ProfileRouter.ResolveProfilesForFiles(_profiles, _selectedFiles);
                var groups = resolved.Where(x => x.ProfileKey != null).GroupBy(x => x.ProfileKey!);

                foreach (var g in groups)
                {
                    var profileKey = g.Key; var profile = _profiles.Profiles[profileKey];

                    if (profile.OutputCleanup?.Enabled == true)
                    {
                        var dir = OutputService.ResolveTargetDirectory(profile.Output, ts);
                        var summary = await Task.Run(() => DataCleanupService.CleanDirectory(dir, profile.OutputCleanup));
                        LogInfo($"DATAクリーン[{profileKey}]: Dir={dir}, Deleted={summary.Deleted}, Failed={summary.Failed}");
                    }

                    foreach (var f in g)
                    {
                        var (dataDest, dataOver) = await Task.Run(() => OutputService.CopySingleFile(f.FilePath, profile.Output, ts));
                        LogInfo($"DATA出力[{profileKey}]: {f.FilePath} → {dataDest} (Overwritten={dataOver})");
                    }

                    foreach (var f in g)
                    {
                        var (bkDest, bkOver) = await Task.Run(() => OutputService.CopySingleFile(f.FilePath, profile.Backup, ts));
                        LogInfo($"BKUP出力[{profileKey}]: {f.FilePath} → {bkDest} (Overwritten={bkOver})");
                    }

                    if (string.Equals(profile.Retention?.Mode, "Days", StringComparison.OrdinalIgnoreCase))
                    {
                        var removed = await Task.Run(() => RetentionService.CleanupByDays(profile.Backup.RootPath, profile.Retention.KeepDays));
                        LogInfo($"ローテーション(BKUP)[{profileKey}]: Removed={removed.Count} フォルダ");
                    }
                }

                var unresolved = resolved.Where(x => x.ProfileKey == null).ToList();
                foreach (var u in unresolved) LogWarn($"未割当: {Path.GetFileName(u.FilePath)}（プロファイル不一致）");

                LogInfo("実行完了");
            }
            catch (Exception ex) { LogError($"実行中エラー: {ex.Message}"); }
        }
    }
}
