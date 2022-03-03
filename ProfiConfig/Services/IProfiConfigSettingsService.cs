using System;

namespace ProfiConfig.Services
{
    public interface IProfiConfigSettingsService
    {
        void LoadSettings();
        void ValidateSettings();
        Int64 GetSerialLeft();
    }
}