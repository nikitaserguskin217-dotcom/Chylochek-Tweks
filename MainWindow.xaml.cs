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
    private string _language = "ru";
    private bool _languageInitialized;

    private readonly Dictionary<DependencyObject, string> _originalTexts = new();

    private readonly Dictionary<string, string> _russian = new()
    {
        ["Overview"] = "Обзор",
        ["Game Config"] = "Настройки игры",
        ["Windows"] = "Windows",
        ["Network"] = "Сеть",
        ["Backup / Restore"] = "Резервная копия",

        ["Performance tools and configuration management"] = "Инструменты производительности и управление настройками",
        ["Edit selected Fortnite settings with automatic backup"] = "Изменение настроек Fortnite с автоматическим резервным копированием",
        ["Shortcuts to native Windows gaming settings"] = "Быстрый доступ к игровым настройкам Windows",
        ["Basic connectivity diagnostics"] = "Проверка сетевого подключения",
        ["Manage configuration snapshots"] = "Управление резервными копиями настроек",

        ["FORTNITE TWEAKS"] = "НАСТРОЙКИ FORTNITE",
        ["Changes are backed up first."] = "Перед изменениями создаётся резервная копия.",

        ["LOCAL MODE"] = "ЛОКАЛЬНЫЙ РЕЖИМ",
        ["Ready to optimize?"] = "Готов к оптимизации?",
        ["Manage Fortnite configuration safely. The app creates a backup before writing changes."] =
            "Безопасное управление настройками Fortnite. Перед изменениями программа создаёт резервную копию.",
        ["Open Game Config"] = "Открыть настройки игры",

        ["FORTNITE CONFIG"] = "КОНФИГУРАЦИЯ FORTNITE",
        ["Not checked"] = "Не проверено",
        ["GameUserSettings.ini"] = "GameUserSettings.ini",
        ["OPERATING SYSTEM"] = "ОПЕРАЦИОННАЯ СИСТЕМА",
        ["Detecting..."] = "Определение...",
        ["BACKUPS"] = "РЕЗЕРВНЫЕ КОПИИ",
        ["Saved config snapshots"] = "Сохранённые копии настроек",
        ["GAME PROCESS"] = "ПРОЦЕСС ИГРЫ",
        ["Not running"] = "Не запущена",
        ["Detection only; no process injection"] = "Только обнаружение; без вмешательства в процесс",

        ["Note: no registry cleaners, timer-resolution tricks, service disabling, or anti-cheat interaction. Windows actions here open native settings pages; they do not silently modify system policy."] =
            "Важно: программа не очищает реестр, не изменяет таймеры, не отключает службы и не взаимодействует с античитом. Кнопки Windows открывают стандартные настройки системы и не меняют их скрытно.",

        ["Config path will be detected automatically."] = "Путь к конфигурации будет определён автоматически.",
        ["Detect config"] = "Найти конфигурацию",
        ["Open config folder"] = "Открыть папку конфигурации",
        ["Frame rate limit (FPS)"] = "Ограничение частоты кадров (FPS)",
        ["Unlimited (0)"] = "Без ограничений (0)",
        ["Resolution"] = "Разрешение",
        ["Disable VSync in config"] = "Отключить VSync в конфигурации",
        ["Only the listed keys are changed. Other INI lines are preserved. Fortnite may rewrite settings when it exits."] =
            "Изменяются только указанные параметры. Остальные строки INI сохраняются. Fortnite может перезаписать настройки при выходе.",
        ["Back up and apply"] = "Создать копию и применить",

        ["Windows gaming settings"] = "Игровые настройки Windows",
        ["These buttons open Windows' own settings. Review and change them manually; this app does not force system-wide changes."] =
            "Эти кнопки открывают стандартные настройки Windows. Изменяйте параметры самостоятельно — программа не вносит принудительных системных изменений.",
        ["Open Game Mode settings"] = "Открыть настройки игрового режима",
        ["Open Graphics settings"] = "Открыть настройки графики",
        ["Open Power settings"] = "Открыть настройки электропитания",

        ["Network diagnostics"] = "Диагностика сети",
        ["ICMP ping measures reachability and round-trip time to the host you enter. It is not a measurement of Fortnite server latency."] =
            "ICMP Ping проверяет доступность указанного адреса и время отклика. Это не измерение задержки до серверов Fortnite.",
        ["Host name or IP"] = "Имя хоста или IP-адрес",
        ["Run 4 pings"] = "Выполнить 4 проверки",

        ["Backup and restore"] = "Резервное копирование и восстановление",
        ["Backups are stored under Documents\\Chylochek-Tweaks\\Backups. Restore replaces the current Fortnite config after creating a safety copy."] =
            "Резервные копии хранятся в Documents\\Chylochek-Tweaks\\Backups. При восстановлении текущая конфигурация Fortnite заменяется после создания дополнительной копии.",
        ["Create backup now"] = "Создать резервную копию",
        ["Available backups"] = "Доступные резервные копии",
        ["Restore selected backup"] = "Восстановить выбранную копию",

        ["Ready."] = "Готово.",
        ["Config not found."] = "Конфигурация не найдена.",
        ["Found"] = "Найдена",
        ["Not found"] = "Не найдена",
        ["Running"] = "Запущена",
        ["Config detected."] = "Конфигурация обнаружена.",
        ["Config not found."] = "Конфигурация не найдена.",
        ["Enter a host name or IP address."] = "Введите имя хоста или IP-адрес.",
        ["Select a backup first."] = "Сначала выберите резервную копию.",
        ["Close Fortnite before editing its configuration."] = "Закройте Fortnite перед изменением конфигурации.",
        ["Close Fortnite before restoring its configuration."] = "Закройте Fortnite перед восстановлением конфигурации.",
        ["Fortnite GameUserSettings.ini was not found."] = "Файл Fortnite GameUserSettings.ini не найден.",
        ["Fortnite config was not found."] = "Конфигурация Fortnite не найдена.",
        ["Resolution must contain numeric width and height."] = "Разрешение должно содержать числовую ширину и высоту.",
        ["Resolution is outside the accepted safety range."] = "Указанное разрешение выходит за допустимые пределы.",
        ["Could not open"] = "Не удалось открыть"
    };

    public MainWindow()
    {
        InitializeComponent();

        Loaded += (_, _) =>
        {
            LoadSavedLanguage();
            RememberOriginalTexts();
            ApplyLanguage();

            _languageInitialized = true;

            RefreshOverview();
        };
    }

    // ---------------- LANGUAGE ----------------

    private string LanguageFilePath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Chylochek-Tweaks",
            "language.txt");

    private void LoadSavedLanguage()
    {
        try
        {
            if (File.Exists(LanguageFilePath))
            {
                string saved = File.ReadAllText(LanguageFilePath).Trim().ToLowerInvariant();

                _language = saved == "en" ? "en" : "ru";
            }
        }
        catch
        {
            _language = "ru";
        }

        LanguageCombo.SelectedIndex = _language == "en" ? 0 : 1;
    }

    private void SaveLanguage()
    {
        try
        {
            string? directory = Path.GetDirectoryName(LanguageFilePath);

            if (directory is not null)
                Directory.CreateDirectory(directory);

            File.WriteAllText(LanguageFilePath, _language);
        }
        catch
        {
            // If saving fails, the selected language still works for this session.
        }
    }

    private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_languageInitialized)
            return;

        if (LanguageCombo.SelectedItem is not ComboBoxItem item)
            return;

        string selectedLanguage = item.Tag?.ToString() ?? "ru";

        if (selectedLanguage != "en" && selectedLanguage != "ru")
            selectedLanguage = "ru";

        if (_language == selectedLanguage)
            return;

        _language = selectedLanguage;

        SaveLanguage();
        ApplyLanguage();
        RefreshOverview();
    }

    private void RememberOriginalTexts()
    {
        _originalTexts.Clear();
        RememberOriginalTextsRecursive(this);
    }

    private void RememberOriginalTextsRecursive(DependencyObject parent)
    {
        if (parent is TextBlock textBlock)
        {
            _originalTexts[parent] = textBlock.Text;
        }
        else if (parent is ContentControl contentControl &&
                 contentControl.Content is string content)
        {
            _originalTexts[parent] = content;
        }

        int count = System.Windows.LogicalTreeHelper.GetChildren(parent).Cast<object>().Count();

        for (int i = 0; i < count; i++)
        {
            object child = System.Windows.LogicalTreeHelper
                .GetChildren(parent)
                .Cast<object>()
                .ElementAt(i);

            if (child is DependencyObject dependencyObject)
                RememberOriginalTextsRecursive(dependencyObject);
        }
    }

    private string T(string english)
    {
        if (_language == "ru" && _russian.TryGetValue(english, out string? translated))
            return translated;

        return english;
    }

    private void ApplyLanguage()
    {
        foreach (var entry in _originalTexts)
        {
            string original = entry.Value;
            string translated = T(original);

            if (entry.Key is TextBlock textBlock)
            {
                textBlock.Text = translated;
            }
            else if (entry.Key is ContentControl contentControl)
            {
                contentControl.Content = translated;
            }
        }

        PageTitle.Text = _currentPage switch
        {
            "Home" => T("Overview"),
            "Config" => T("Game Config"),
            "Windows" => T("Windows"),
            "Network" => T("Network"),
            "Backup" => T("Backup / Restore"),
            _ => T("Overview")
        };

        PageSubtitle.Text = _currentPage switch
        {
            "Home" => T("Performance tools and configuration management"),
            "Config" => T("Edit selected Fortnite settings with automatic backup"),
            "Windows" => T("Shortcuts to native Windows gaming settings"),
            "Network" => T("Basic connectivity diagnostics"),
            "Backup" => T("Manage configuration snapshots"),
            _ => T("Performance tools and configuration management")
        };

        StatusText.Text = T(_lastStatusEnglish);

        if (_configPath is null)
        {
            ConfigPathText.Text = _language == "ru"
                ? "Конфигурация не найдена. Запустите Fortnite один раз или найдите файл вручную."
                : "Not found. Launch Fortnite once or locate the file manually.";
        }
        else
        {
            ConfigPathText.Text = _configPath;
        }
    }

    // ---------------- OVERVIEW ----------------

    private string _currentPage = "Home";
    private string _lastStatusEnglish = "Ready.";

    private void RefreshOverview()
    {
        OsInfo.Text = Environment.OSVersion.VersionString;

        CpuInfo.Text = _language == "ru"
            ? $"{Environment.ProcessorCount} логических процессоров"
            : $"{Environment.ProcessorCount} logical processors";

        bool gameRunning =
            Process.GetProcessesByName("FortniteClient-Win64-Shipping").Length > 0;

        GameProcess.Text = gameRunning ? T("Running") : T("Not running");

        _configPath = _config.FindConfigPath();

        ConfigStatus.Text = _configPath is not null && File.Exists(_configPath)
            ? T("Found")
            : T("Not found");

        if (_configPath is null)
        {
            ConfigPathText.Text = _language == "ru"
                ? "Конфигурация не найдена. Запустите Fortnite один раз или найдите файл вручную."
                : "Not found. Launch Fortnite once or locate the file manually.";
        }
        else
        {
            ConfigPathText.Text = _configPath;
        }

        RefreshBackups();
    }

    // ---------------- NAVIGATION ----------------

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page)
            return;

        _currentPage = page;

        HomePage.Visibility = page == "Home" ? Visibility.Visible : Visibility.Collapsed;
        ConfigPage.Visibility = page == "Config" ? Visibility.Visible : Visibility.Collapsed;
        WindowsPage.Visibility = page == "Windows" ? Visibility.Visible : Visibility.Collapsed;
        NetworkPage.Visibility = page == "Network" ? Visibility.Visible : Visibility.Collapsed;
        BackupPage.Visibility = page == "Backup" ? Visibility.Visible : Visibility.Collapsed;

        ApplyLanguage();

        if (page == "Backup")
            RefreshBackups();
    }

    private void OpenConfig_Click(object sender, RoutedEventArgs e)
    {
        Nav_Click(new Button { Tag = "Config" }, e);
    }

    // ---------------- CONFIG ----------------

    private void DetectConfig_Click(object sender, RoutedEventArgs e)
    {
        _configPath = _config.FindConfigPath();

        ConfigPathText.Text = _configPath ??
            (_language == "ru" ? "Конфигурационный файл не найден." : "Config file not found.");

        ConfigStatus.Text = _configPath is null
            ? T("Not found")
            : T("Found");

        SetStatus(_configPath is null
            ? "Config not found."
            : "Config detected.");
    }

    private void OpenConfigFolder_Click(object sender, RoutedEventArgs e)
    {
        _configPath ??= _config.FindConfigPath();

        if (_configPath is null)
        {
            SetStatus("Config not found.");
            return;
        }

        OpenPath(Path.GetDirectoryName(_configPath)!);
    }

    private void ApplyConfig_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _configPath ??= _config.FindConfigPath();

            if (_configPath is null)
                throw new FileNotFoundException("Fortnite GameUserSettings.ini was not found.");

            if (Process.GetProcessesByName("FortniteClient-Win64-Shipping").Length > 0)
                throw new InvalidOperationException("Close Fortnite before editing its configuration.");

            int fps = FpsCombo.SelectedIndex switch
            {
                0 => 60,
                1 => 120,
                2 => 144,
                3 => 165,
                4 => 180,
                5 => 240,
                6 => 360,
                7 => 0,
                _ => 165
            };

            if (!int.TryParse(WidthBox.Text, out int width) ||
                !int.TryParse(HeightBox.Text, out int height))
            {
                throw new ArgumentException("Resolution must contain numeric width and height.");
            }

            if (width is < 640 or > 7680 || height is < 480 or > 4320)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(width),
                    "Resolution is outside the accepted safety range.");
            }

            string backup = _backups.CreateBackup(_configPath);

            _config.Apply(
                _configPath,
                fps,
                width,
                height,
                VsyncCheck.IsChecked == true);

            RefreshBackups();

            SetStatus(
                _language == "ru"
                    ? $"Настройки применены. Создана копия: {Path.GetFileName(backup)}"
                    : $"Applied. Backup created: {Path.GetFileName(backup)}");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // ---------------- BACKUPS ----------------

    private void BackupNow_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _configPath ??= _config.FindConfigPath();

            if (_configPath is null)
                throw new FileNotFoundException("Fortnite config was not found.");

            string path = _backups.CreateBackup(_configPath);

            RefreshBackups();

            SetStatus(
                _language == "ru"
                    ? $"Резервная копия создана: {Path.GetFileName(path)}"
                    : $"Backup created: {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void RefreshBackups()
    {
        var backups = _backups.ListBackups();

        BackupList.ItemsSource = backups;
        BackupCount.Text = backups.Count.ToString();
    }

    private void RestoreBackup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (BackupList.SelectedItem is not string selected)
                throw new InvalidOperationException("Select a backup first.");

            _configPath ??= _config.FindConfigPath();

            if (_configPath is null)
                throw new FileNotFoundException("Fortnite config was not found.");

            if (Process.GetProcessesByName("FortniteClient-Win64-Shipping").Length > 0)
                throw new InvalidOperationException("Close Fortnite before restoring its configuration.");

            string source = Path.Combine(_backups.BackupDirectory, selected);

            _backups.RestoreBackup(source, _configPath);

            SetStatus(
                _language == "ru"
                    ? $"Восстановлено: {selected}. Перед этим создана дополнительная копия."
                    : $"Restored {selected}. A safety backup was created first.");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // ---------------- NETWORK ----------------

    private async void Ping_Click(object sender, RoutedEventArgs e)
    {
        string host = HostBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(host))
        {
            SetStatus("Enter a host name or IP address.");
            return;
        }

        PingButton.IsEnabled = false;

        PingOutput.Text = _language == "ru"
            ? $"Проверка {host}...\r\n"
            : $"Pinging {host}...\r\n";

        try
        {
            using var ping = new Ping();

            for (int i = 0; i < 4; i++)
            {
                try
                {
                    PingReply reply = await ping.SendPingAsync(host, 2500);

                    if (reply.Status == IPStatus.Success)
                    {
                        PingOutput.AppendText(
                            $"Reply from {reply.Address}: time={reply.RoundtripTime}ms TTL={reply.Options?.Ttl}\r\n");
                    }
                    else
                    {
                        PingOutput.AppendText(
                            _language == "ru"
                                ? $"Запрос {i + 1}: {reply.Status}\r\n"
                                : $"Request {i + 1}: {reply.Status}\r\n");
                    }
                }
                catch (Exception ex)
                {
                    PingOutput.AppendText(
                        _language == "ru"
                            ? $"Запрос {i + 1}: {ex.Message}\r\n"
                            : $"Request {i + 1}: {ex.Message}\r\n");
                }
            }
        }
        finally
        {
            PingButton.IsEnabled = true;
        }
    }

    // ---------------- WINDOWS SETTINGS ----------------

    private void GameMode_Click(object sender, RoutedEventArgs e)
    {
        OpenPath("ms-settings:gaming-gamemode");
    }

    private void Graphics_Click(object sender, RoutedEventArgs e)
    {
        OpenPath("ms-settings:display-graphics");
    }

    private void Power_Click(object sender, RoutedEventArgs e)
    {
        OpenPath("ms-settings:powersleep");
    }

    // ---------------- HELPERS ----------------

    private static void OpenPath(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo(path)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Could not open",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void SetStatus(string message)
    {
        _lastStatusEnglish = message;
        StatusText.Text = message;
    }

    private void ShowError(Exception ex)
    {
        string message = ex.Message;

        if (_language == "ru")
        {
            if (message == "Select a backup first.")
                message = "Сначала выберите резервную копию.";
            else if (message == "Fortnite config was not found.")
                message = "Конфигурация Fortnite не найдена.";
            else if (message == "Fortnite GameUserSettings.ini was not found.")
                message = "Файл Fortnite GameUserSettings.ini не найден.";
            else if (message == "Close Fortnite before editing its configuration.")
                message = "Закройте Fortnite перед изменением конфигурации.";
            else if (message == "Close Fortnite before restoring its configuration.")
                message = "Закройте Fortnite перед восстановлением конфигурации.";
            else if (message == "Resolution must contain numeric width and height.")
                message = "Разрешение должно содержать числовую ширину и высоту.";
            else if (message == "Resolution is outside the accepted safety range.")
                message = "Указанное разрешение выходит за допустимые пределы.";
        }

        MessageBox.Show(
            message,
            "Chylochek-Tweaks",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }
}
