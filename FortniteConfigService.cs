using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ChylochekTweaks.Services;

public sealed class FortniteConfigService
{
    public string? FindConfigPath()
    {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string candidate = Path.Combine(local, "FortniteGame", "Saved", "Config", "WindowsClient", "GameUserSettings.ini");
        return File.Exists(candidate) ? candidate : null;
    }

    public void Apply(string path, int fps, int width, int height, bool disableVsync)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Config file disappeared.", path);
        var lines = File.ReadAllLines(path, Encoding.UTF8).ToList();

        SetIniValue(lines, "/Script/FortniteGame.FortGameUserSettings", "FrameRateLimit", fps.ToString(System.Globalization.CultureInfo.InvariantCulture));
        SetIniValue(lines, "/Script/Engine.GameUserSettings", "ResolutionSizeX", width.ToString());
        SetIniValue(lines, "/Script/Engine.GameUserSettings", "ResolutionSizeY", height.ToString());
        SetIniValue(lines, "/Script/Engine.GameUserSettings", "LastUserConfirmedResolutionSizeX", width.ToString());
        SetIniValue(lines, "/Script/Engine.GameUserSettings", "LastUserConfirmedResolutionSizeY", height.ToString());
        if (disableVsync)
            SetIniValue(lines, "/Script/Engine.GameUserSettings", "bUseVSync", "False");

        string temp = path + ".chylochek.tmp";
        File.WriteAllLines(temp, lines, new UTF8Encoding(false));
        File.Move(temp, path, true);
    }

    private static void SetIniValue(List<string> lines, string section, string key, string value)
    {
        int start = lines.FindIndex(x => x.Trim().Equals($"[{section}]", StringComparison.OrdinalIgnoreCase));
        if (start < 0)
        {
            if (lines.Count > 0 && !string.IsNullOrWhiteSpace(lines[^1])) lines.Add("");
            lines.Add($"[{section}]");
            lines.Add($"{key}={value}");
            return;
        }

        int end = lines.FindIndex(start + 1, x => Regex.IsMatch(x.Trim(), @"^\[.+\]$"));
        if (end < 0) end = lines.Count;
        var matcher = new Regex(@"^\s*" + Regex.Escape(key) + @"\s*=", RegexOptions.IgnoreCase);
        for (int i = start + 1; i < end; i++)
        {
            if (matcher.IsMatch(lines[i]))
            {
                lines[i] = $"{key}={value}";
                return;
            }
        }
        lines.Insert(end, $"{key}={value}");
    }
}
