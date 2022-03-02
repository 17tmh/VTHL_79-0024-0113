using ProfiConfig.Model;
using ProfiConfig.Properties;
using System.IO;

namespace ProfiConfig.BusinessLogic
{
    public class ProfiConfigSettingsService
    {
        ProfiConfigSettings _profiConfigSettings;

        public void ReadSettings()
        {
            _profiConfigSettings = ProfiConfigSettings.FromJson(File.ReadAllText(Resources.ConfigDataDirectoryPath));
        }

        public void ValidateSettings()
        {
            _profiConfigSettings.ValidateManufacturer();
            _profiConfigSettings.ValidateMacAndSerial();
        }


    }
}
