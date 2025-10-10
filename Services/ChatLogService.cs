using ChatBox.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBox.Services
{
    /// <summary>
    /// Service for logging chat interactions to a text file
    /// </summary>
    public class ChatLogService : IChatLogService
    {
        private readonly string _logFilePath;
        private readonly object _lockObject = new object();

        public string LogFilePath => _logFilePath;

        public ChatLogService(string? logFilePath = null)
        {
            if (string.IsNullOrEmpty(logFilePath))
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string projectRoot = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\..\..\.."));
                string historyDir = Path.Combine(projectRoot, "History");
                Directory.CreateDirectory(historyDir);
                _logFilePath = Path.Combine(historyDir, "ChatBox_log.txt");
            }
            else
            {
                _logFilePath = logFilePath;
            }
        }




        public async Task LogMessageAsync(ChatModel message)
        {
            if (message == null) return;

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] [{message.Role.ToUpper()}]: {message.Content}";

            await AppendToLogFileAsync(logEntry);
        }

        public async Task LogChatHistoryAsync(IEnumerable<ChatModel> messages)
        {
            if (messages == null || !messages.Any()) return;

            var logEntries = new List<string>();
            var sessionHeader = $"\n========== Chat Session - {DateTime.Now:yyyy-MM-dd HH:mm:ss} ==========";
            logEntries.Add(sessionHeader);

            foreach (var message in messages)
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var logEntry = $"[{timestamp}] [{message.Role.ToUpper()}]: {message.Content}";
                logEntries.Add(logEntry);
            }

            logEntries.Add("========== End of Session ==========\n");

            await WriteToLogFileAsync(logEntries);
        }

        public async Task LogInteractionAsync(ChatModel userMessage, ChatModel assistantMessage)
        {
            if (userMessage == null || assistantMessage == null) return;

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntries = new List<string>
            {
                $"\n--- Interaction [{timestamp}] ---",
                $"[USER]: {userMessage.Content}",
                $"[ASSISTANT]: {assistantMessage.Content}",
                "--- End Interaction ---"
            };

            await AppendToLogFileAsync(logEntries);
        }

        public async Task ClearLogAsync()
        {
            try
            {
                lock (_lockObject)
                {
                    File.WriteAllText(_logFilePath, string.Empty);
                }
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to clear log file: {ex.Message}", ex);
            }
        }

        private async Task AppendToLogFileAsync(string logEntry)
        {
            await AppendToLogFileAsync(new[] { logEntry });
        }

        private async Task AppendToLogFileAsync(IEnumerable<string> logEntries)
        {
            try
            {
                lock (_lockObject)
                {
                    File.AppendAllLines(_logFilePath, logEntries, Encoding.UTF8);
                }
                await Task.CompletedTask;
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException($"Access denied when writing to log file '{_logFilePath}'. Please check file permissions: {ex.Message}", ex);
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new InvalidOperationException($"Directory not found for log file '{_logFilePath}': {ex.Message}", ex);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"IO error when writing to log file '{_logFilePath}': {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Unexpected error when writing to log file '{_logFilePath}': {ex.Message}", ex);
            }
        }

        private async Task WriteToLogFileAsync(IEnumerable<string> logEntries)
        {
            try
            {
                lock (_lockObject)
                {
                    File.WriteAllLines(_logFilePath, logEntries, Encoding.UTF8);
                }
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to write to log file '{_logFilePath}': {ex.Message}", ex);
            }
        }
    }
}
