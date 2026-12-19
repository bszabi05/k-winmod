using System;
using System.IO;
using System.Threading.Tasks;

namespace MyTool.Services
{
    public static class LoggerService
    {
        private static readonly string LogDirectory = ResolveLogDirectory();
        private static readonly object LockObject = new object();

        // When deployed inside a 'bin' subfolder, place Logs in the parent root folder
        private static string ResolveLogDirectory()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (Path.GetFileName(baseDir).Equals("bin", StringComparison.OrdinalIgnoreCase))
            {
                DirectoryInfo? parent = Directory.GetParent(baseDir);
                if (parent != null)
                {
                    return Path.Combine(parent.FullName, "Logs");
                }
            }
            return Path.Combine(baseDir, "Logs");
        }

       
        static LoggerService()
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }
            }
            catch { }
        }

       //log type: info
        public static void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        // log type: error
        public static void LogError(string message, Exception? ex = null)
        {
            string fullMessage = ex != null ? $"{message} | Exception: {ex.Message} \nStackTrace: {ex.StackTrace}" : message;
            WriteLog("ERROR", fullMessage);
        }

        public static string GetLogDirectory()
        {
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
            return LogDirectory;
        }

        public static int ClearLogs()
        {
            int deleted = 0;
            lock (LockObject)
            {
                try
                {
                    if (Directory.Exists(LogDirectory))
                    {
                        foreach (var file in Directory.GetFiles(LogDirectory, "*.log"))
                        {
                            try
                            {
                                File.Delete(file);
                                deleted++;
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }
            return deleted;
        }

       // writing log to file
        private static void WriteLog(string level, string message)
        {
            string fileName = $"log_{DateTime.Now:dd_MM_yyyy}.log";
            string logFilePath = Path.Combine(LogDirectory, fileName);

            string logLine = $"[{DateTime.Now:dd_MM_yyyy HH:mm:ss}] [{level}] {message}{Environment.NewLine}";

            lock (LockObject)
            {
                try
                {
                    File.AppendAllText(logFilePath, logLine);
                }
                catch (Exception)
                {
                }
            }
        }
    }
}