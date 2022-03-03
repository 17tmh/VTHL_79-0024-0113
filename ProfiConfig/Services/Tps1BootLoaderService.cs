using ProfiConfig.Model;
using ProfiConfig.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public class Tps1BootLoaderService : ITps1BootLoaderService
    {
        private string _tps1EraseFlashFilePath;
        private string _tps1StarterFilePath;

        public Tps1BootLoaderService()
        {
            _tps1EraseFlashFilePath = Resources.ConfigDataDirectoryPath + @"\" + Resources.Tps1EraseFlashFile;
            _tps1StarterFilePath = Resources.ConfigDataDirectoryPath + @"\" + Resources.Tps1StarterFile;
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_tps1EraseFlashFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_tps1EraseFlashFilePath}\r\n" +
                                                $"Please check your setup!");
            }

            if (!File.Exists(_tps1StarterFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_tps1StarterFilePath}\r\n" +
                                                $"Please check your setup!");
            }
        }
    }
}
