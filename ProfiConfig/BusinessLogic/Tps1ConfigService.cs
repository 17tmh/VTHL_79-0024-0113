using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.Model;
using ProfiConfig.Properties;

namespace ProfiConfig.BusinessLogic
{
    public class Tps1ConfigService : ITps1ConfigService
    {
        private IProfinetDevice _profinetDevice;
        private string _configXmlFilePath;
        private IPAddress _destinationIp;
        private IPAddress _sourceIp;

        public Tps1ConfigService()
        {
            _destinationIp = IPAddress.Parse(Resources.Tps1ConfiguratorSourceIp);
            _sourceIp = IPAddress.Parse(Resources.Tps1ConfiguratorSourceIp);
        }

        public void SetDevice(IProfinetDevice profinetDevice)
        {
            _profinetDevice = profinetDevice;
            _configXmlFilePath = Resources.ConfigDataDirectoryPath + @"\" + _profinetDevice.ConfigXmlFile;
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_configXmlFilePath))
            {
                throw new FileNotFoundException($"File not found: {_configXmlFilePath}\r\n" +
                    "Please check your setup!");
            }
        }
    }
}
