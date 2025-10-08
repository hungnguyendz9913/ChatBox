using ChatBox.Services;
using ChatBox.Models;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System;
using System.Net.Http;

namespace ChatBox.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        private readonly Ollama _ollama;
        private readonly Action<string> _showError;
        
        public ObservableCollection<ChatModel> Messages { get; } = new();
        public string _promt = string.Empty;
        public string Prompt
        {
            get => _promt;
            set => Set(ref _promt, value);
        }
        public RelayCommand SendCommand { get; }
        
        public ChatViewModel(Ollama ollama, Action<string> showError)
        {
            _ollama = ollama;
            _showError = showError;
            //SendCommand = new RelayCommand(async () => await SendAsync(), () => !string.IsNullOrWhiteSpace(Prompt));
            SendCommand = new RelayCommand(async () => await SendAsync());
        }

        private async Task SendAsync()
        {
            if (string.IsNullOrWhiteSpace(Prompt))
                return;

            var userMessage = Prompt;
            Messages.Add(new ChatModel { Role = "user", Content = userMessage });
            Prompt = string.Empty;

            try
            {
                var responseText = await _ollama.GenerateAsync(userMessage);
                Messages.Add(new ChatModel { Role = "assistant", Content = responseText });
            }
            catch (HttpRequestException ex)
            {
                _showError($"Lỗi kết nối tới API: {ex.Message}\nVui lòng kiểm tra lại Endpoint!");
                Messages.Add(new ChatModel { Role = "system", Content = "[Lỗi kết nối]" });
            }
            catch (TaskCanceledException)
            {
                _showError("Yêu cầu timeout! Vui lòng kiểm tra lại Endpoint và kết nối mạng.");
                Messages.Add(new ChatModel { Role = "system", Content = "[Timeout]" });
            }
            catch (InvalidOperationException ex)
            {
                _showError(ex.Message);
                Messages.Add(new ChatModel { Role = "system", Content = "[Lỗi cấu hình]" });
            }
            catch (Exception ex)
            {
                _showError($"Lỗi không xác định: {ex.Message}");
                Messages.Add(new ChatModel { Role = "system", Content = "[Lỗi]" });
            }
        }
    }
}
