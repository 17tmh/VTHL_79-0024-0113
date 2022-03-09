using ProfiConfig.Events;
using ProfiConfig.Model;
using ProfiConfig.Properties;
using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Exceptions;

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

        public Tps1UpdaterService()
        {
            EventAggregator.Instance.Subscribe<ProfinetDeviceSelectedEvent>(OnDeviceSelected);
        }

        private void OnDeviceSelected(ProfinetDeviceSelectedEvent obj)
        {
            _tps1UpdaterControlFilePath = Resources.ConfigDataDirectoryPath + @"\" + ProfinetDeviceInfo.CurrentDevice.Tps1UpdaterControlFile;
            _updaterImageFilePath = Resources.ConfigDataDirectoryPath + @"\" + ProfinetDeviceInfo.CurrentDevice.UpdaterImageFile;
            _targetImageFilePath = Resources.ConfigDataDirectoryPath + @"\" + ProfinetDeviceInfo.CurrentDevice.TargetImageFile;

            if (File.Exists(_tps1UpdaterControlFilePath))
            {
                File.Delete(_tps1UpdaterControlFilePath);
            }

            _controlFileContentUpdater = GenerateConrolFileContent(updateTarget: false);
            _controlFileContentTarget = GenerateConrolFileContent(updateTarget: true);
        }

        private string GenerateConrolFileContent(bool updateTarget)
        {
            return $"UpdateTarget  = {updateTarget.ToInt()}\r\n" +
                   $"TargetFName   = {ProfinetDeviceInfo.CurrentDevice.TargetImageFile}\r\n" +
                   $"NextBoot      = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdateUpdater = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdaterFName  = {ProfinetDeviceInfo.CurrentDevice.UpdaterImageFile}";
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
                    throw new ReachedUnreachableCodeException();
            }
        }
    }
}
