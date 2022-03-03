namespace ProfiConfig.Services
{
    public interface IProfiConfigSettingsService
    {
        void LoadSettings();
        void ValidateSettings();
    }
}