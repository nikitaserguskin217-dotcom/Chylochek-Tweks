
using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace ChylochekTweaks;

public partial class App : Application
{
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        "Chylochek-Error.txt"
    );

    public App()
    {
        DispatcherUnhandledException += OnDispatcherException;
    }

    private void OnDispatcherException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            File.WriteAllText(LogPath, e.Exception.ToString());
        }
        catch
        {
            // Logging failed.
        }

        MessageBox.Show(
            $"Ошибка запуска приложения:\n\n{e.Exception.Message}\n\nПодробности сохранены на рабочем столе.",
            "Chylochek-Tweaks",
            MessageBoxButton.OK,
            MessageBoxImage.Error
        );

        e.Handled = true;
    }
}
