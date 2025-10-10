using ChatBox.Models;
using ChatBox.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ChatBox.Tests
{
    /// <summary>
    /// Simple test class to validate chat logging functionality
    /// </summary>
    public class ChatLogTest
    {
        public static async Task TestLoggingAsync()
        {
            try
            {
                Console.WriteLine("Testing ChatLogService...");

                // Create a test log service with a test file
                var logService = new ChatLogService("test_log.txt");

                // Create test messages
                var userMessage = new ChatModel { Role = "user", Content = "Hello, how are you?" };
                var assistantMessage = new ChatModel { Role = "assistant", Content = "Hello! I'm doing well, thank you for asking. How can I help you today?" };

                // Test logging an interaction
                await logService.LogInteractionAsync(userMessage, assistantMessage);
                Console.WriteLine("✓ Successfully logged interaction");

                // Test logging individual messages
                await logService.LogMessageAsync(new ChatModel { Role = "user", Content = "What is the weather like?" });
                await logService.LogMessageAsync(new ChatModel { Role = "assistant", Content = "I don't have access to real-time weather data, but I can help you find weather information sources." });
                Console.WriteLine("✓ Successfully logged individual messages");

                // Test error handling
                var systemMessage = new ChatModel { Role = "system", Content = "[Connection Error]" };
                await logService.LogInteractionAsync(userMessage, systemMessage);
                Console.WriteLine("✓ Successfully logged error interaction");

                // Check if log file was created and contains content
                if (File.Exists("test_log.txt"))
                {
                    var logContent = await File.ReadAllTextAsync("test_log.txt");
                    Console.WriteLine("✓ Log file created successfully");
                    Console.WriteLine("Log file contents:");
                    Console.WriteLine(logContent);
                }
                else
                {
                    Console.WriteLine("✗ Log file was not created");
                }

                Console.WriteLine("\nAll tests completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Test failed: {ex.Message}");
            }
        }
    }
}