using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using ProfiConfig.Common.Model;

namespace ProfiConfig.Common.Handlers
{
    public static class CurrentSettingsHandler
    {
        [AllowNull]
        public static ProfiConfigSettings CurrentSettings { get; private set; }

        public static void Load(string filePath)
        {
            try
            {
                CurrentSettings = ProfiConfigSettings.FromJson(File.ReadAllText(filePath));
                if (CurrentSettings == null)
                    throw new JsonException();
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

        public static void Write(string filePath)
        {
            File.WriteAllText(filePath, CurrentSettings.ToJson());
        }

        public static void ValidateManufacturer()
        {
            if (!ManufacturerInfoProvider.IsValidManufacturer(CurrentSettings.Manufacturer))
            {
                throw new InvalidDataException($"Invalid manufacturer found!\r\n\r\n" +
                                               $"Please contact VTHL.");
            }
        }

        public static void ValidateSerialLeft()
        {
            if (CurrentSettings.GetSerialLeft() == 0)
            {
                throw new Exception("There are no more free MacAddresses and SerialNumbers left!\r\n" +
                                    "Please contact VTHL to get new ones.");
            }
        }

        public static void ValidateMacLeftSerialLeftRatio()
        {
            if (!CurrentSettings.HasCorrectMacLeftSerialLeftRatio())
            {
                throw new InvalidDataException($"Number of free MacAddresses and\r\nnumber of free SerialNumbers do not match!\r\n\r\n" +
                                               $"Please contact VTHL.");
            }
        }

        public static void ValidateFsprogExePath()
        {
            if (!File.Exists(CurrentSettings.FsprogExePath))
            {
                throw new FileNotFoundException($"File not found:\r\n\r\n" +
                                                $"{CurrentSettings.FsprogExePath}\r\n\r\n" +
                                                $"Please check your setup!");
            }
        }

        public static void ValidateTpsFwUpdaterIsRunning()
        {
            string processName = "TPSFWUpdater";
            if (Process.GetProcessesByName(processName).Length == 0)
            {
                throw new InvalidOperationException($"{processName} is not running.\r\n\r\n" +
                                                    $"Please check your setup!");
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
