using ProfiConfig.Model;
using ProfiConfig.Properties;
using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.BusinessLogic
{
    public class Tps1UpdaterService : ITps1UpdaterService
    {
        enum LoadSelector
        {
            Updater,
            Target
        }

        private IProfinetDevice _profinetDevice;
        private string _tps1UpdaterControlFilePath;
        private string _updaterImageFilePath;
        private string _targetImageFilePath;
        private string _controlFileContentUpdater;
        private string _controlFileContentTarget;

        public void SetDevice(IProfinetDevice profinetDevice)
        {
            _profinetDevice = profinetDevice;
            _tps1UpdaterControlFilePath = Resources.ConfigDataDirectoryPath + @"\" + _profinetDevice.Tps1UpdaterControlFile;
            _updaterImageFilePath = Resources.ConfigDataDirectoryPath + @"\" + _profinetDevice.UpdaterImageFile;
            _targetImageFilePath = Resources.ConfigDataDirectoryPath + @"\" + _profinetDevice.TargetImageFile;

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
                   $"TargetFName   = {_profinetDevice.TargetImageFile}\r\n" +
                   $"NextBoot      = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdateUpdater = {(!updateTarget).ToInt()}\r\n" +
                   $"UpdaterFName  = {_profinetDevice.UpdaterImageFile}";
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_updaterImageFilePath))
            {
                throw new FileNotFoundException($"File not found: {_updaterImageFilePath}\r\n" +
                    "Please check your setup!");
            }

            if (!File.Exists(_targetImageFilePath))
            {
                throw new FileNotFoundException($"File not found: {_targetImageFilePath}\r\n" +
                    "Please check your setup!");
            }
        }
    }
}
