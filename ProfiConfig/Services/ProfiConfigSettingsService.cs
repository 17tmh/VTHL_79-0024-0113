using ProfiConfig.Model;
using ProfiConfig.Properties;
using System;
using System.IO;

namespace ProfiConfig.Services
{
    public class ProfiConfigSettingsService : IProfiConfigSettingsService
    {
        ProfiConfigSettings _profiConfigSettings;

        public void LoadSettings()
        {
            _profiConfigSettings = ProfiConfigSettings.FromJson(File.ReadAllText(Resources.ProfiConfigSettingsFilePath));
        }

        public void ValidateSettings()
        {
#if RELEASE
            _profiConfigSettings.ValidateFsprogExePath();
#endif
            _profiConfigSettings.ValidateManufacturer();
            _profiConfigSettings.ValidateMacSerialRatio();
        }

        public Int64 GetSerialLeft() => _profiConfigSettings.SerialLeft;
    }
}
