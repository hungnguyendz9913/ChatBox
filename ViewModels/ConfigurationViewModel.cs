using ChatBox.Services;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace ChatBox.ViewModels
{
    public class ConfigurationViewModel : BaseViewModel
    {
        private const string EndpointKey = "Endpoint";
        private const string ModelKey = "Model";

        private readonly ISettingsService _settingsService;
        private readonly Ollama _ollama;

        private string _endpoint = string.Empty;
        private string _model = string.Empty;
        private string _notificationMessage = string.Empty;
        private bool _isNotificationVisible = false;
        private bool _isSuccess = false;

        public string Endpoint
        {
            get => _endpoint;
            set => Set(ref _endpoint, value);
        }

        public string Model
        {
            get => _model;
            set => Set(ref _model, value);
        }

        public string NotificationMessage
        {
            get => _notificationMessage;
            set => Set(ref _notificationMessage, value);
        }

        public bool IsNotificationVisible
        {
            get => _isNotificationVisible;
            set => Set(ref _isNotificationVisible, value);
        }

        public bool IsSuccess
        {
            get => _isSuccess;
            set => Set(ref _isSuccess, value);
        }

        public RelayCommand SaveConfigCommand { get; }

        public ConfigurationViewModel(ISettingsService settingsService, Ollama ollama)
        {
            _settingsService = settingsService;
            _ollama = ollama;

            // Load settings
            Endpoint = _settingsService.GetSetting(EndpointKey, "http://127.0.0.1:11434");
            Model = _settingsService.GetSetting(ModelKey, "gpt-oss:20b");

            // Apply to service
            _ollama.Endpoint = Endpoint;
            _ollama.Model = Model;

            SaveConfigCommand = new RelayCommand(async () => await SaveConfigAsync());
        }

        private async Task SaveConfigAsync()
        {
            var endpoint = Endpoint.Trim();
            var model = Model.Trim();

            // Validate endpoint
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                ShowError("Endpoint không được để trống!");
                return;
            }

            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out Uri? uriResult) ||
                (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            {
                ShowError("Endpoint không hợp lệ! Vui lòng nhập URL đúng định dạng (http:// hoặc https://)");
                return;
            }

            // Validate model
            if (string.IsNullOrWhiteSpace(model))
            {
                ShowError("Model không được để trống!");
                return;
            }

            // Test connection to endpoint
            try
            {
                using var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(5);

                var testUrl = $"{endpoint.TrimEnd('/')}/api/tags";
                var response = await httpClient.GetAsync(testUrl);

                if (!response.IsSuccessStatusCode)
                {
                    ShowError($"Không thể kết nối tới Endpoint! Mã lỗi: {response.StatusCode}");
                    return;
                }

                // Save if validation passes
                _settingsService.SaveSetting(EndpointKey, endpoint);
                _settingsService.SaveSetting(ModelKey, model);

                _ollama.Endpoint = endpoint;
                _ollama.Model = model;

                // Show success message
                ShowSuccess("Cấu hình đã được lưu và kết nối thành công!");
            }
            catch (TaskCanceledException)
            {
                ShowError("Không thể kết nối tới Endpoint! Timeout - vui lòng kiểm tra lại URL và kết nối mạng.");
            }
            catch (HttpRequestException ex)
            {
                ShowError($"Lỗi kết nối: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi không xác định: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            IsSuccess = false;
            NotificationMessage = message;
            IsNotificationVisible = true;
        }

        private void ShowSuccess(string message)
        {
            IsSuccess = true;
            NotificationMessage = message;
            IsNotificationVisible = true;
        }
    }
}

