using ChatBox.Services;
using ChatBox.Models;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Windows.ApplicationModel.Chat;

namespace ChatBox.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        private readonly Ollama _ollama;
        public ObservableCollection<ChatModel> Messages { get; } = new();
        public string _promt = string.Empty;
        public string Prompt
        {
            get => _promt;
            set => Set(ref _promt, value);
        }
        public RelayCommand SendCommand { get; }
        public ChatViewModel(Ollama ollama)
        {
            _ollama = ollama;
            //SendCommand = new RelayCommand(async () => await SendAsync(), () => !string.IsNullOrWhiteSpace(Prompt));
            SendCommand = new RelayCommand(async () => await SendAsync());

        }

        private async Task SendAsync()
        {
            Messages.Add(new ChatModel { Role = "user", Content = Prompt });

            var responseText = await _ollama.GenerateAsync(Prompt);

            Messages.Add(new ChatModel { Role = "assistant", Content = responseText });

            Prompt = string.Empty;
        }
    }
}
