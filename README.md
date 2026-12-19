# Chylochek-Tweaks

A Windows 11 WPF utility for managing selected Fortnite `GameUserSettings.ini` values and creating/restoring backups.

## Requirements

- Windows 10/11 x64
- .NET 8 SDK (Windows desktop workload / WPF targeting pack)
- Visual Studio 2022 17.8+ with **.NET desktop development**, or the .NET 8 SDK

## Build

Open a Developer PowerShell in this directory:

```powershell
dotnet restore .\Chylochek-Tweaks.csproj
dotnet build .\Chylochek-Tweaks.csproj -c Release
```

Run:

```powershell
dotnet run --project .\Chylochek-Tweaks.csproj -c Release
```

Publish a self-contained x64 build:

```powershell
dotnet publish .\Chylochek-Tweaks.csproj -c Release -r win-x64 --self-contained true
```

## Included

- Detects the standard local Fortnite `GameUserSettings.ini` path.
- Edits selected frame-rate and resolution values, and optionally disables VSync.
- Creates a timestamped backup before every apply and restore.
- Restores a selected backup after first backing up the current config.
- Opens native Windows Game Mode, Graphics, and Power settings.
- Runs basic ICMP ping diagnostics.

## Important implementation notes

- The Fortnite process must be closed before applying or restoring the config.
- Only the named INI keys are edited; unrelated lines are retained.
- The app does not inject into Fortnite, modify anti-cheat, change services, alter registry policy, or claim guaranteed FPS gains.
- Fortnite updates can change config behavior. The app does not verify in-game results.
- If the config file is not found, launch Fortnite once and check that the standard path exists.


## Build EXE automatically with GitHub Actions

The repository includes `.github/workflows/build-windows.yml`. Upload the extracted project to a GitHub repository, then open **Actions → Build Windows EXE → Run workflow**. When the run finishes, download the `Chylochek-Tweaks-win-x64` artifact. The artifact contains the self-contained Windows x64 executable.
