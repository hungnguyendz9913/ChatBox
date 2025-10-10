using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ChatBox.Services;
using ChatBox.ViewModels;
using System.Threading.Tasks;
using System;

namespace ChatBox.Views
{
    public sealed partial class ChatPage : Page
    {
        private readonly Ollama _ollama;
        private readonly ChatViewModel _chatViewModel;
        private readonly ConfigurationViewModel _configViewModel;

        public ChatPage()
        {
            InitializeComponent();

            // Initialize services
            var settingsService = new LocalSettingsService();
            _ollama = new Ollama();
            var chatLogService = new ChatLogService();

            // Initialize ViewModels
            _configViewModel = new ConfigurationViewModel(settingsService, _ollama);
            _chatViewModel = new ChatViewModel(_ollama, chatLogService, message =>
            {
                // Show error in chat ViewModel through config notification
                _configViewModel.IsSuccess = false;
                _configViewModel.NotificationMessage = message;
                _configViewModel.IsNotificationVisible = true;
            });

            // Set DataContext (for chat messages)
            DataContext = _chatViewModel;

            // Subscribe to collection changes for auto-scroll
            _chatViewModel.Messages.CollectionChanged += Messages_CollectionChanged;
        }

        private async void Messages_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Auto scroll to bottom when new message is added
            // Use multiple attempts with delays to ensure WebView2 content is rendered
            await ScrollToBottomWithRetryAsync();
        }

        private async Task ScrollToBottomWithRetryAsync()
        {
            // Retry multiple times with increasing delays to ensure content is fully loaded
            var delays = new[] { 50, 100, 200, 300, 500 };

            foreach (var delay in delays)
            {
                await Task.Delay(delay);

                // Scroll to bottom with smooth animation
                ChatScroller.ChangeView(null, ChatScroller.ScrollableHeight, null, disableAnimation: false);
            }
        }

        private void SendMessage_KeyboardAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            // Handle keyboard shortcut (UI-specific logic)
            if (_chatViewModel.SendCommand?.CanExecute(null) == true)
            {
                _chatViewModel.SendCommand.Execute(null);
                args.Handled = true;
            }
        }
    }
}
