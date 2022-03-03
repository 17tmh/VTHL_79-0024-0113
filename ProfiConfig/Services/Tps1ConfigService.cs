using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.Events;
using ProfiConfig.Model;
using ProfiConfig.Properties;

namespace ProfiConfig.Services
{
    public class Tps1ConfigService : ITps1ConfigService
    {
        private IPAddress _destinationIp;
        private IPAddress _sourceIp;
        private string _configXmlFilePath;

        public Tps1ConfigService()
        {
            _destinationIp = IPAddress.Parse(Resources.Tps1ConfiguratorSourceIp);
            _sourceIp = IPAddress.Parse(Resources.Tps1ConfiguratorSourceIp);
            EventAggregator.Instance.Subscribe<ProfinetDeviceSelectedEvent>(OnDeviceSelected);
        }

        private void OnDeviceSelected(ProfinetDeviceSelectedEvent _)
        {
            _configXmlFilePath = Resources.ConfigDataDirectoryPath + @"\" + ProfinetDeviceInfo.CurrentDevice.ConfigXmlFile;
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_configXmlFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_configXmlFilePath}\r\n" +
                                                $"Please check your setup!");
            }
        }
    }
}
