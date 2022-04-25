using ProfiConfig.Common.Model;
using System.Text.Json;

namespace ProfiConfig.Common.Handlers
{
    public static class ProfiConfigSettingsHandler
    {
        public static ProfiConfigSettings CurrentSettings { get; private set; }

        public static void LoadCurrentSettings(string filePath)
        {
            try
            {
                CurrentSettings = ProfiConfigSettings.FromJson(File.ReadAllText(filePath));
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"File not found:\r\n\r\n" +
                                                $"{filePath}\r\n\r\n" +
                                                $"Please check your setup!");
            }
            catch (JsonException)
            {
                throw new JsonException($"Invalid JSON in file:\r\n" +
                                        $"{filePath}\r\n" +
                                        $"Please check your setup!");
            }
        }

        public static void WriteCurrentSettings(string filePath)
        {
            File.WriteAllText(filePath, CurrentSettings.ToJson());
        }

        public static void ValidateFsprogExePath()
        {
            if (!File.Exists(CurrentSettings.FsprogExePath))
                throw new FileNotFoundException($"File not found:\r\n\r\n" +
                                                $"{CurrentSettings.FsprogExePath}\r\n\r\n" +
                                                $"Please check your setup!");
        }

        public static void ValidateManufacturer()
        {
            if (ManufacturerInfoProvider.IsValidManufacturer(CurrentSettings.Manufacturer) == false)
            {
                throw new InvalidDataException($"Invalid manufacturer found!\r\n\r\n" +
                                                $"Please contact VTHL.");
            }
        }

        public static void ValidateMacSerialRatio()
        {
            if (!CurrentSettings.HasCorrectMacLeftSerialLeftRatio())
            {
                throw new InvalidDataException($"Number of free MacAddresses and number of free SerialNumbers do not match!\r\n\r\n" +
                                                $"Please contact VTHL.");
            }
        }


        public static void Update(DateTimeOffset timestamp)
        {
            CurrentSettings = new ProfiConfigSettings(
                CurrentSettings.TimestampCreated,
                timestamp,
                CurrentSettings.Manufacturer,
                CurrentSettings.MacAddressMin,
                CurrentSettings.MacAddressMax,
                CurrentSettings.SerialNumberMin,
                CurrentSettings.SerialNumberMax,
                CurrentSettings.NextFreeMacAddress.GetIncremented(3),
                CurrentSettings.NextFreeSerialNumber.GetIncremented(1),
                CurrentSettings.FsprogExePath);
        }

    }
}
