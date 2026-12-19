using System.Diagnostics;
using System.IO;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using ChylochekTweaks.Services;

namespace ChylochekTweaks;

public partial class MainWindow : Window
{
    private readonly FortniteConfigService _config = new();
    private readonly BackupService _backups = new();
    private string? _configPath;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => RefreshOverview();
    }

    private void RefreshOverview()
    {
        OsInfo.Text = $"{Environment.OSVersion.VersionString}";
        CpuInfo.Text = $"{Environment.ProcessorCount} logical processors";
        GameProcess.Text = Process.GetProcessesByName("FortniteClient-Win64-Shipping").Length > 0 ? "Running" : "Not running";
        _configPath = _config.FindConfigPath();
        ConfigStatus.Text = _configPath is not null && File.Exists(_configPath) ? "Found" : "Not found";
        ConfigPathText.Text = _configPath ?? "Not found. Launch Fortnite once or locate the file manually.";
        RefreshBackups();
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page) return;
        HomePage.Visibility = page == "Home" ? Visibility.Visible : Visibility.Collapsed;
        ConfigPage.Visibility = page == "Config" ? Visibility.Visible : Visibility.Collapsed;
        WindowsPage.Visibility = page == "Windows" ? Visibility.Visible : Visibility.Collapsed;
        NetworkPage.Visibility = page == "Network" ? Visibility.Visible : Visibility.Collapsed;
        BackupPage.Visibility = page == "Backup" ? Visibility.Visible : Visibility.Collapsed;
        PageTitle.Text = page switch { "Home" => "Overview", "Config" => "Game Config", "Windows" => "Windows", "Network" => "Network", _ => "Backup / Restore" };
        PageSubtitle.Text = page switch { "Home" => "Performance tools and configuration management", "Config" => "Edit selected Fortnite settings with automatic backup", "Windows" => "Shortcuts to native Windows gaming settings", "Network" => "Basic connectivity diagnostics", _ => "Manage configuration snapshots" };
        if (page == "Backup") RefreshBackups();
    }

    private void OpenConfig_Click(object sender, RoutedEventArgs e) => Nav_Click(new Button { Tag = "Config" }, e);

    private void DetectConfig_Click(object sender, RoutedEventArgs e)
    {
        _configPath = _config.FindConfigPath();
        ConfigPathText.Text = _configPath ?? "Config file not found.";
        ConfigStatus.Text = _configPath is null ? "Not found" : "Found";
        SetStatus(_configPath is null ? "Config not found." : "Config detected.");
    }

    private void OpenConfigFolder_Click(object sender, RoutedEventArgs e)
    {
        _configPath ??= _config.FindConfigPath();
        if (_configPath is null) { SetStatus("Config file not found."); return; }
        OpenPath(Path.GetDirectoryName(_configPath)!);
    }

    private void ApplyConfig_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _configPath ??= _config.FindConfigPath();
            if (_configPath is null) throw new FileNotFoundException("Fortnite GameUserSettings.ini was not found.");
            if (Process.GetProcessesByName("FortniteClient-Win64-Shipping").Length > 0)
                throw new InvalidOperationException("Close Fortnite before editing its configuration.");

            int fps = FpsCombo.SelectedIndex switch { 0 => 60, 1 => 120, 2 => 144, 3 => 165, 4 => 180, 5 => 240, 6 => 360, 7 => 0, _ => 165 };
            if (!int.TryParse(WidthBox.Text, out int width) || !int.TryParse(HeightBox.Text, out int height))
                throw new ArgumentException("Resolution must contain numeric width and height.");
            if (width is < 640 or > 7680 || height is < 480 or > 4320)
                throw new ArgumentOutOfRangeException(nameof(width), "Resolution is outside the accepted safety range.");

            string backup = _backups.CreateBackup(_configPath);
            _config.Apply(_configPath, fps, width, height, VsyncCheck.IsChecked == true);
            RefreshBackups();
            SetStatus($"Applied. Backup created: {Path.GetFileName(backup)}");
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void BackupNow_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _configPath ??= _config.FindConfigPath();
            if (_configPath is null) throw new FileNotFoundException("Fortnite config was not found.");
            string path = _backups.CreateBackup(_configPath);
            RefreshBackups();
            SetStatus($"Backup created: {Path.GetFileName(path)}");
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void RefreshBackups()
    {
        BackupList.ItemsSource = _backups.ListBackups();
        BackupCount.Text = _backups.ListBackups().Count.ToString();
    }

    private void RestoreBackup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (BackupList.SelectedItem is not string selected) throw new InvalidOperationException("Select a backup first.");
            _configPath ??= _config.FindConfigPath();
            if (_configPath is null) throw new FileNotFoundException("Fortnite config was not found.");
            if (Process.GetProcessesByName("FortniteClient-Win64-Shipping").Length > 0)
                throw new InvalidOperationException("Close Fortnite before restoring its configuration.");
            string source = Path.Combine(_backups.BackupDirectory, selected);
            _backups.RestoreBackup(source, _configPath);
            SetStatus($"Restored {selected}. A safety backup was created first.");
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async void Ping_Click(object sender, RoutedEventArgs e)
    {
        string host = HostBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(host)) { SetStatus("Enter a host name or IP address."); return; }
        PingButton.IsEnabled = false;
        PingOutput.Text = $"Pinging {host}...\r\n";
        try
        {
            using var ping = new Ping();
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    PingReply reply = await ping.SendPingAsync(host, 2500);
                    PingOutput.AppendText(reply.Status == IPStatus.Success
                        ? $"Reply from {reply.Address}: time={reply.RoundtripTime}ms TTL={reply.Options?.Ttl}\r\n"
                        : $"Request {i + 1}: {reply.Status}\r\n");
                }
                catch (Exception ex) { PingOutput.AppendText($"Request {i + 1}: {ex.Message}\r\n"); }
            }
        }
        finally { PingButton.IsEnabled = true; }
    }

    private void GameMode_Click(object sender, RoutedEventArgs e) => OpenPath("ms-settings:gaming-gamemode");
    private void Graphics_Click(object sender, RoutedEventArgs e) => OpenPath("ms-settings:display-graphics");
    private void Power_Click(object sender, RoutedEventArgs e) => OpenPath("ms-settings:powersleep");

    private static void OpenPath(string path)
    {
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Could not open", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void SetStatus(string message) => StatusText.Text = message;
    private static void ShowError(Exception ex) => MessageBox.Show(ex.Message, "Chylochek-Tweaks", MessageBoxButton.OK, MessageBoxImage.Warning);
}
