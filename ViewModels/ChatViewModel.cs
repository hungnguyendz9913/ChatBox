using ChatBox.Models;
using ChatBox.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace ChatBox.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        private readonly Ollama _ollama;
        private readonly IChatLogService _chatLogService;
        private readonly Action<string> _showError;
        
        public ObservableCollection<ChatModel> Messages { get; } = new();
        public string _promt = string.Empty;
        public string Prompt
        {
            get => _promt;
            set => Set(ref _promt, value);
        }
        public RelayCommand SendCommand { get; }
        
        public ChatViewModel(Ollama ollama, IChatLogService chatLogService, Action<string> showError)
        {
            _ollama = ollama;
            _chatLogService = chatLogService;
            _showError = showError;
            //SendCommand = new RelayCommand(async () => await SendAsync(), () => !string.IsNullOrWhiteSpace(Prompt));
            SendCommand = new RelayCommand(async () => await SendAsync());
        }

        private async Task SendAsync()
        {
            if (string.IsNullOrWhiteSpace(Prompt))
                return;

            var userMessage = new ChatModel { Role = "user", Content = Prompt };
            Messages.Add(userMessage);
            Prompt = string.Empty;

            ChatModel? assistantMessage = null;

            try
            {
                var responseText = await _ollama.GenerateAsync(userMessage.Content);
                assistantMessage = new ChatModel { Role = "assistant", Content = responseText };
                Messages.Add(assistantMessage);

                // Log the completed ask-answer interaction
                await LogInteractionAsync(userMessage, assistantMessage);
            }
            catch (HttpRequestException ex)
            {
                var errorMessage = $"Lỗi kết nối tới API: {ex.Message}\nVui lòng kiểm tra lại Endpoint!";
                _showError(errorMessage);
                assistantMessage = new ChatModel { Role = "system", Content = "[Lỗi kết nối]" };
                Messages.Add(assistantMessage);
                
                // Log the error interaction
                await LogInteractionAsync(userMessage, assistantMessage);
            }
            catch (TaskCanceledException)
            {
                var errorMessage = "Yêu cầu timeout! Vui lòng kiểm tra lại Endpoint và kết nối mạng.";
                _showError(errorMessage);
                assistantMessage = new ChatModel { Role = "system", Content = "[Timeout]" };
                Messages.Add(assistantMessage);
                
                // Log the timeout interaction
                await LogInteractionAsync(userMessage, assistantMessage);
            }
            catch (InvalidOperationException ex)
            {
                _showError(ex.Message);
                assistantMessage = new ChatModel { Role = "system", Content = "[Lỗi cấu hình]" };
                Messages.Add(assistantMessage);
                
                // Log the configuration error interaction
                await LogInteractionAsync(userMessage, assistantMessage);
            }
            catch (Exception ex)
            {
                var errorMessage = $"Lỗi không xác định: {ex.Message}";
                _showError(errorMessage);
                assistantMessage = new ChatModel { Role = "system", Content = "[Lỗi]" };
                Messages.Add(assistantMessage);
                
                // Log the general error interaction
                await LogInteractionAsync(userMessage, assistantMessage);
            }
        }

        private async Task LogInteractionAsync(ChatModel userMessage, ChatModel? assistantMessage)
        {
            try
            {
                if (assistantMessage != null)
                {
                    await _chatLogService.LogInteractionAsync(userMessage, assistantMessage);
                }
            }
            catch (Exception ex)
            {
                _showError($"Cannot write to log file: {ex.Message}");
            }
        }
    }
}
