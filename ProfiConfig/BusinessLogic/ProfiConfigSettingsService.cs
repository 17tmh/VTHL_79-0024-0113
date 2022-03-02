using ProfiConfig.Model;
using ProfiConfig.Properties;
using System.IO;

namespace ProfiConfig.BusinessLogic
{
    public class ProfiConfigSettingsService : IProfiConfigSettingsService
    {
        ProfiConfigSettings _profiConfigSettings;

        public void LoadSettings()
        {
            _profiConfigSettings = ProfiConfigSettings.FromJson(File.ReadAllText(Resources.ConfigDataDirectoryPath));
        }

        public void ValidateSettings()
        {
#if RELEASE
            _profiConfigSettings.ValidateFsprogExePath();
#endif
            _profiConfigSettings.ValidateManufacturer();
            _profiConfigSettings.ValidateMacAndSerial();
        }


    }
}
