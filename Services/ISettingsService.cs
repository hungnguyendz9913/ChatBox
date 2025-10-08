namespace ChatBox.Services
{
    public interface ISettingsService
    {
        string GetSetting(string key, string defaultValue);
        void SaveSetting(string key, string value);
    }
}

