using ProfiConfig.Common.Exceptions;
using ProfiConfig.Common.Handlers;
using ProfiConfig.Common.Model;
using ProfiConfig.Common.Utils;
using ProfiConfig.Properties;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public enum Tps1UpdaterSelector
    {
        Updater,
        Target
    }

    public class Tps1UpdaterService : ITps1UpdaterService
    {
        private string _tps1UpdaterControlFilePath;
        private string _updaterImageFilePath;
        private string _targetImageFilePath;
        private string _controlFileContentUpdater;
        private string _controlFileContentTarget;

        public void ConsumeSelectedDevice()
        {
            _tps1UpdaterControlFilePath = Resources.ConfigDataDirectory + ProfinetDeviceHandler.CurrentDevice.Tps1UpdaterControlFile;
            _updaterImageFilePath = Resources.ConfigDataDirectory + ProfinetDeviceHandler.CurrentDevice.UpdaterImageFile;
            _targetImageFilePath = Resources.ConfigDataDirectory + ProfinetDeviceHandler.CurrentDevice.TargetImageFile;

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
                   $"TargetFName   = {ProfinetDeviceHandler.CurrentDevice.TargetImageFile}\r\n" +
                   $"NextBoot      = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdateUpdater = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdaterFName  = {ProfinetDeviceHandler.CurrentDevice.UpdaterImageFile}";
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
