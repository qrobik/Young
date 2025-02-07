using System.Text;

namespace YoungGeneral.Utility
{
    public static class DebugUtility
    {
        private static FileStream _logStream = null!;
        private static bool _usingLog;

        public static void StopUsingLogFile()
        {
            _usingLog = false;
            _logStream?.Dispose();
        }

        public static void Log(string message)
        {
            if (_usingLog == false)
            {
                _usingLog = true;

                _logStream = File.Open(Directory.GetCurrentDirectory() + "\\log.txt", FileMode.OpenOrCreate);
                _logStream.Seek(0, SeekOrigin.End);
            }

            byte[] info = Encoding.UTF8.GetBytes($"[{DateTime.UtcNow} Utc] {message}\n");
            _logStream.Write(info, 0, info.Length);
        }

        public static void LogWithPrint(string message)
        {
            Log(message);
            Console.WriteLine(message);
        }

        public static void ColorPrinting(string message, ConsoleColor foregroundColor)
        {
            Console.ForegroundColor = foregroundColor;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
