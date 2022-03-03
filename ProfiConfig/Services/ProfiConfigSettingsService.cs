using ProfiConfig.Model;
using ProfiConfig.Properties;
using System;
using System.IO;
using System.Text.Json;

namespace ProfiConfig.Services
{
    public class ProfiConfigSettingsService : IProfiConfigSettingsService
    {
        ProfiConfigSettings _profiConfigSettings;

        public void LoadSettings()
        {
            try
            {
                _profiConfigSettings = ProfiConfigSettings.FromJson(File.ReadAllText(Resources.ProfiConfigSettingsFilePath));
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{Resources.ProfiConfigSettingsFilePath}\r\n" +
                                                $"Please check your setup!");
            }
            catch (JsonException)
            {
                throw new JsonException($"Invalid JSON in file:\r\n" +
                                        $"{Resources.ProfiConfigSettingsFilePath}\r\n" +
                                        $"Please check your setup!");
            }
            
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
