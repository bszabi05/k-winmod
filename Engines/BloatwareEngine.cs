using MyTool.Models;
using MyTool.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace MyTool.Engines
{
    public class BloatwareEngine
    {
        private record BloatwareCatalogEntry(string PackageName, string DisplayName, string Category, string Description);

        // Curated safe-removal catalog to prevent uninstalling critical Windows components
        private static readonly List<BloatwareCatalogEntry> SafeCatalog = new()
        {
            new("Microsoft.549981C3F5F10", "Cortana", "Assistant", "Legacy Microsoft voice assistant."),
            new("Microsoft.Copilot", "Microsoft Copilot", "Assistant", "Pre-installed Windows AI assistant app."),
            new("Microsoft.BingNews", "Microsoft News", "News & Info", "News feed and desktop notification alerts."),
            new("Microsoft.BingWeather", "MSN Weather", "News & Info", "Pre-installed weather forecast application."),
            new("Microsoft.BingSearch", "Bing Web Search", "News & Info", "Bing web search integration package."),
            new("Microsoft.MicrosoftSolitaireCollection", "Microsoft Solitaire", "Gaming", "Pre-installed card games with ads."),
            new("Microsoft.GamingApp", "Xbox App", "Gaming", "Xbox PC gaming storefront and social client."),
            new("Microsoft.XboxGamingOverlay", "Xbox Game Bar", "Gaming", "In-game overlay and screen recording tool."),
            new("Microsoft.Xbox.TCUI", "Xbox Live UI", "Gaming", "Xbox Live background UI integration."),
            new("Microsoft.XboxSpeechToTextOverlay", "Xbox Speech Overlay", "Gaming", "Xbox Live speech-to-text overlay."),
            new("Clipchamp.Clipchamp", "Clipchamp", "Media", "Pre-installed Microsoft video editor."),
            new("Microsoft.ZuneMusic", "Media Player / Groove", "Media", "Pre-installed audio and media player."),
            new("Microsoft.ZuneVideo", "Movies & TV", "Media", "Microsoft Store video playback and store app."),
            new("Microsoft.Microsoft3DViewer", "3D Viewer", "Media", "Legacy 3D model viewer application."),
            new("Microsoft.MSPaint", "Paint 3D", "Media", "Legacy 3D modeling and drawing app."),
            new("Microsoft.GetHelp", "Get Help", "Support", "Windows support and automated help app."),
            new("Microsoft.Getstarted", "Microsoft Tips", "Support", "Windows onboarding tips and tutorials."),
            new("Microsoft.WindowsFeedbackHub", "Feedback Hub", "Support", "Diagnostic telemetry and feedback tool."),
            new("Microsoft.YourPhone", "Phone Link", "Communication", "Android and iOS phone companion app."),
            new("Microsoft.People", "Microsoft People", "Communication", "Legacy Windows contacts application."),
            new("Microsoft.SkypeApp", "Skype", "Communication", "Pre-installed Skype messaging client."),
            new("MSTeams", "Microsoft Teams", "Communication", "Pre-installed personal Teams client."),
            new("Microsoft.Todos", "Microsoft To Do", "Productivity", "Cloud task and reminder application."),
            new("Microsoft.PowerAutomateDesktop", "Power Automate", "Productivity", "Desktop workflow automation app."),
            new("Microsoft.WindowsMaps", "Windows Maps", "Utilities", "Pre-installed offline maps application.")
        };

        /// <summary>
        /// Scans installed Windows Appx packages and matches them against the safe bloatware catalog.
        /// </summary>
        public async Task<List<BloatwareApp>> GetInstalledBloatwareAsync()
        {
            return await Task.Run(() =>
            {
                var installedApps = new List<BloatwareApp>();

                try
                {
                    LoggerService.LogInfo("Scanning installed Windows Appx packages for removable bloatware...");

                    string psCommand = "Get-AppxPackage | ForEach-Object { $_.Name + '|' + $_.PackageFullName }";
                    ProcessStartInfo psInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCommand}\"",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    string output = string.Empty;
                    using (Process? psProcess = Process.Start(psInfo))
                    {
                        if (psProcess != null)
                        {
                            output = psProcess.StandardOutput.ReadToEnd();
                            psProcess.WaitForExit();
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(output))
                    {
                        var installedMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        string[] lines = output.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                        foreach (string line in lines)
                        {
                            string[] parts = line.Split('|', 2);
                            if (parts.Length == 2)
                            {
                                string pkgName = parts[0].Trim();
                                string fullName = parts[1].Trim();
                                if (!installedMap.ContainsKey(pkgName))
                                {
                                    installedMap[pkgName] = fullName;
                                }
                            }
                        }

                        foreach (var entry in SafeCatalog)
                        {
                            if (installedMap.TryGetValue(entry.PackageName, out string? fullName))
                            {
                                installedApps.Add(new BloatwareApp
                                {
                                    Name = entry.DisplayName,
                                    PackageName = entry.PackageName,
                                    PackageFullName = fullName,
                                    Category = entry.Category,
                                    Description = entry.Description
                                });
                            }
                        }
                    }

                    LoggerService.LogInfo($"Bloatware scan completed. Found {installedApps.Count} removable app(s).");
                }
                catch (Exception ex)
                {
                    LoggerService.LogError("Error scanning installed bloatware packages", ex);
                }

                return installedApps
                    .OrderBy(a => a.Category, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            });
        }

        /// <summary>
        /// Uninstalls the specified Appx package via PowerShell Remove-AppxPackage.
        /// </summary>
        public async Task<bool> RemoveBloatwareAsync(BloatwareApp app)
        {
            return await Task.Run(() =>
            {
                try
                {
                    LoggerService.LogInfo($"Uninstalling bloatware package '{app.Name}' ({app.PackageFullName})...");

                    string target = !string.IsNullOrWhiteSpace(app.PackageFullName)
                        ? app.PackageFullName
                        : app.PackageName;

                    string psCommand = $"Remove-AppxPackage -Package '{target}' -ErrorAction Stop";

                    ProcessStartInfo psInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCommand}\"",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process? psProcess = Process.Start(psInfo))
                    {
                        if (psProcess != null)
                        {
                            string error = psProcess.StandardError.ReadToEnd();
                            psProcess.WaitForExit();

                            if (psProcess.ExitCode == 0)
                            {
                                LoggerService.LogInfo($"Successfully uninstalled '{app.Name}'.");
                                return true;
                            }
                            else
                            {
                                LoggerService.LogError($"Failed to uninstall '{app.Name}': {error}");
                                return false;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerService.LogError($"Critical error uninstalling '{app.Name}'", ex);
                }

                return false;
            });
        }
    }
}
