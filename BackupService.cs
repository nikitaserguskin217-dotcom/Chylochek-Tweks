using System.IO;

namespace ChylochekTweaks.Services;

public sealed class BackupService
{
    public string BackupDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "Chylochek-Tweaks", "Backups");

    public string CreateBackup(string sourceFile)
    {
        if (!File.Exists(sourceFile)) throw new FileNotFoundException("Source config does not exist.", sourceFile);
        Directory.CreateDirectory(BackupDirectory);
        string name = $"GameUserSettings_{DateTime.Now:yyyyMMdd_HHmmss_fff}.ini";
        string destination = Path.Combine(BackupDirectory, name);
        File.Copy(sourceFile, destination, false);
        return destination;
    }

    public List<string> ListBackups()
    {
        if (!Directory.Exists(BackupDirectory)) return [];
        return Directory.GetFiles(BackupDirectory, "GameUserSettings_*.ini")
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .Select(Path.GetFileName)
            .Where(x => x is not null)
            .Cast<string>()
            .ToList();
    }

    public void RestoreBackup(string backupFile, string destination)
    {
        if (!File.Exists(backupFile)) throw new FileNotFoundException("Selected backup does not exist.", backupFile);
        if (!File.Exists(destination)) throw new FileNotFoundException("Current Fortnite config does not exist.", destination);
        CreateBackup(destination);
        string temp = destination + ".restore.tmp";
        File.Copy(backupFile, temp, true);
        File.Move(temp, destination, true);
    }
}
