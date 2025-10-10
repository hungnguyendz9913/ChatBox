using ChatBox.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChatBox.Services
{
    /// <summary>
    /// Interface for chat logging service
    /// </summary>
    public interface IChatLogService
    {
        /// <summary>
        /// Gets the path to the log file
        /// </summary>
        string LogFilePath { get; }

        /// <summary>
        /// Log a single chat message to file
        /// </summary>
        /// <param name="message">The chat message to log</param>
        Task LogMessageAsync(ChatModel message);

        /// <summary>
        /// Log the entire chat history to file
        /// </summary>
        /// <param name="messages">Collection of chat messages</param>
        Task LogChatHistoryAsync(IEnumerable<ChatModel> messages);

        /// <summary>
        /// Log a complete ask-answer interaction
        /// </summary>
        /// <param name="userMessage">User's question</param>
        /// <param name="assistantMessage">Assistant's response</param>
        Task LogInteractionAsync(ChatModel userMessage, ChatModel assistantMessage);

        /// <summary>
        /// Clear the log file
        /// </summary>
        Task ClearLogAsync();
    }
}