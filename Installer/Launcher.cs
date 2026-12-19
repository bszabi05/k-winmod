using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

[assembly: AssemblyTitle("K-WinMod")]
[assembly: AssemblyDescription("K-WinMod System Optimization & Diagnostic Utility")]
[assembly: AssemblyCompany("kotrabdev")]
[assembly: AssemblyProduct("K-WinMod")]
[assembly: AssemblyCopyright("Copyright © 2026 kotrabdev")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace KWinModLauncher
{
    /// <summary>
    /// Root entry point that launches the WinUI 3 application from the 'bin' directory.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            string rootDir = AppDomain.CurrentDomain.BaseDirectory;
            string binDir = Path.Combine(rootDir, "bin");
            string coreExePath = Path.Combine(binDir, "K-WinMod.Core.exe");

            if (!File.Exists(coreExePath))
            {
                return;
            }

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = coreExePath,
                    WorkingDirectory = binDir,
                    Arguments = args.Length > 0 ? string.Join(" ", args) : string.Empty,
                    UseShellExecute = true
                };

                Process.Start(startInfo);
            }
            catch
            {
            }
        }
    }
}
