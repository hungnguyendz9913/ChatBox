using System;
using System.IO;
using System.Threading.Tasks;

namespace ChatBox.Utils
{
    //public interface ILogger
    //{
    //    Task LogAsync(string message);
    //}

    public class Logger : ILogger
    {
        private readonly string _logFilePath;

        public Logger(string? logFilePath = null)
        {
            _logFilePath = string.IsNullOrEmpty(logFilePath) ? "log.txt" : logFilePath;
        }

        public async Task LogAsync(string message)
        {
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}";
            await File.AppendAllTextAsync(_logFilePath, logEntry);
        }
    }
}