using Windows.Storage;

namespace ChatBox.Services
{
    public class LocalSettingsService : ISettingsService
    {
        private readonly ApplicationDataContainer _settings = ApplicationData.Current.LocalSettings;

        public string GetSetting(string key, string defaultValue)
        {
            return (_settings.Values[key] as string) ?? defaultValue;
        }

        public void SaveSetting(string key, string value)
        {
            _settings.Values[key] = value;
        }
    }
}

