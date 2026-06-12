using System;
using System.IO;

namespace Swift_Bill.Api
{
    public static class Logger
    {
        private static readonly string LogPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "logs.txt"
        );

        public static void Log(string message)
        {
            try
            {
                File.AppendAllText(
                    LogPath,
                    $"[{DateTime.Now}] {message}{Environment.NewLine}"
                );
            }
            catch
            {
                // Avoid crash due to logging failure
                
            }
        }

        public static void LogException(Exception ex)
        {
            Log($"ERROR: {ex.Message}\n{ex.StackTrace}");
        }
    }
}