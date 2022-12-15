using ProfiConfig.Common.Handlers;
using ProfiConfig.Common.Properties;
using ProfiConfig.Utils.Exceptions;
using ProfiConfig.Utils.Extensions;

namespace ProfiConfig.Common.Tps1
{
    public enum Tps1UpdaterSelector
    {
        Updater,
        Target
    }

    public class Tps1UpdaterService
    {
        private string _tps1UpdaterControlFilePath = string.Empty;
        private string _updaterImageFilePath = string.Empty;
        private string _targetImageFilePath = string.Empty;
        private string _controlFileContentUpdater = string.Empty;
        private string _controlFileContentTarget = string.Empty;

        public void ConsumeSelectedDevice()
        {
            _tps1UpdaterControlFilePath = $"{Resources.ConfigDataDirectory}/{ProfinetHardwareHandler.CurrentHardware.Tps1UpdaterControlFile}";
            _updaterImageFilePath = $"{Resources.ConfigDataDirectory}/{ProfinetHardwareHandler.CurrentHardware.UpdaterImageFile}";
            _targetImageFilePath = $"{Resources.ConfigDataDirectory}/{ProfinetHardwareHandler.CurrentHardware.TargetImageFile}";

            if (File.Exists(_tps1UpdaterControlFilePath))
            {
                File.Delete(_tps1UpdaterControlFilePath);
            }

            _controlFileContentUpdater = GenerateConrolFileContent(updateTarget: false);
            _controlFileContentTarget = GenerateConrolFileContent(updateTarget: true);
        }

        private static string GenerateConrolFileContent(bool updateTarget)
        {
            return $"UpdateTarget  = {updateTarget.ToInt()}\r\n" +
                   $"TargetFName   = {ProfinetHardwareHandler.CurrentHardware.TargetImageFile}\r\n" +
                   $"NextBoot      = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdateUpdater = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdaterFName  = {ProfinetHardwareHandler.CurrentHardware.UpdaterImageFile}";
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_updaterImageFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_updaterImageFilePath}\r\n" +
                                                $"Please check your setup!");
            }

            if (!File.Exists(_targetImageFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_targetImageFilePath}\r\n" +
                                                $"Please check your setup!");
            }
        }

        public void DeleteControlFile()
        {
            File.Delete(_tps1UpdaterControlFilePath);
        }

        public async Task WriteControlFileAsync(Tps1UpdaterSelector selector, CancellationToken token)
        {
            await File.WriteAllTextAsync(_tps1UpdaterControlFilePath, GetContent(selector), token);
        }

        private string GetContent(Tps1UpdaterSelector selector)
        {
            switch (selector)
            {
                case Tps1UpdaterSelector.Updater:
                    return _controlFileContentUpdater;
                case Tps1UpdaterSelector.Target:
                    return _controlFileContentTarget;
                default:
                    throw new UnreachableCodeException();
            }
        }
    }
}
