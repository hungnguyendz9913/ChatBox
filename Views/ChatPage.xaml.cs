using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage; // LocalSettings
using ChatBox.Services;
using ChatBox.ViewModels;

namespace ChatBox.Views
{
    public sealed partial class ChatPage : Page
    {
        private const string EndpointKey = "Endpoint";
        private const string ModelKey = "Model";
        private readonly ApplicationDataContainer _ls = ApplicationData.Current.LocalSettings;

        private readonly Ollama _ollama = new(); // tạm tạo trong Page

        public ChatPage()
        {
            InitializeComponent();

            var endpoint = (_ls.Values[EndpointKey] as string) ?? "http://127.0.0.1:11434";
            var model = (_ls.Values[ModelKey] as string) ?? "gpt-oss:20b";

            EndpointBox.Text = endpoint;
            ModelBox.Text = model;

            _ollama.Endpoint = endpoint;
            _ollama.Model = model;

            DataContext = new ChatViewModel(_ollama);
        }

        private void SaveConfig_Click(object sender, RoutedEventArgs e)
        {
            var endpoint = EndpointBox.Text.Trim();
            var model = ModelBox.Text.Trim();

            _ls.Values[EndpointKey] = endpoint;
            _ls.Values[ModelKey] = model;

            _ollama.Endpoint = endpoint;
            _ollama.Model = model;
        }
    }
}
