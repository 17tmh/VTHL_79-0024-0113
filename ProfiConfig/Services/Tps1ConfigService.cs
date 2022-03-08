using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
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


        public async Task SendConfig(CancellationToken token)
        {
            MacAddress macEthernet = ProfiConfigSettings.CurrentSettings.NextFreeMacAddress;
            MacAddress macPort1 = ProfiConfigSettings.CurrentSettings.NextFreeMacAddress.GetIncremented(1);
            MacAddress macPort2 = ProfiConfigSettings.CurrentSettings.NextFreeMacAddress.GetIncremented(2);

            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = ProfiConfigSettings.CurrentSettings.FsprogExePath;
            info.ArgumentList.Add(_configXmlFilePath);
            info.ArgumentList.Add(_destinationIp.ToString());
            info.ArgumentList.Add(_sourceIp.ToString());
            info.ArgumentList.Add(macPort1.ToStringNoSeperator());
            info.ArgumentList.Add(macPort2.ToStringNoSeperator());
            info.ArgumentList.Add(macEthernet.ToStringNoSeperator());
            info.ArgumentList.Add(ProfiConfigSettings.CurrentSettings.NextFreeSerialNumber.ToString());

            using (Process process = Process.Start(info))
            {
                await process.WaitForExitAsync(token);
                if (process.ExitCode != 0)
                {
                    throw new Exception($"Error in FS_PROG.exe, ended with exit code {process.ExitCode}");
                }
            }

        }


        //private async Task ConfigAsync()
        //{
        //    try
        //    {
        //        _ctsConfig = new CancellationTokenSource();
        //        _mainView.StatusTextBoxAppendLine($"Checking connection ...");
        //        if (await IsPingableAsync(destIP, 10, _ctsConfig.Token) == false)
        //        {
        //            throw new Exception($"Error: Cannot ping {destIP} from {srcIP}. Check your network.");
        //        }
        //        _mainView.StatusTextBoxAppendLine($"Success: Can ping {destIP} from {srcIP}.");

        //        MacAddress macEthernet = _settings.NextFreeMacAddress;
        //        MacAddress macPort1 = _settings.NextFreeMacAddress.GetIncremented(1);
        //        MacAddress macPort2 = _settings.NextFreeMacAddress.GetIncremented(2);

        //        ProcessStartInfo info = new ProcessStartInfo();
        //        info.FileName = _settings.PathToFsprogExe;
        //        info.ArgumentList.Add(_configXml);
        //        info.ArgumentList.Add(destIP.ToString());
        //        info.ArgumentList.Add(srcIP.ToString());
        //        info.ArgumentList.Add(macPort1.ToStringNoSeperator());
        //        info.ArgumentList.Add(macPort2.ToStringNoSeperator());
        //        info.ArgumentList.Add(macEthernet.ToStringNoSeperator());
        //        info.ArgumentList.Add(_settings.NextFreeSerialNumber.ToString());

        //        _mainView.StatusTextBoxAppendLine("Starting FSProg.exe");

        //        using (Process process = Process.Start(info))
        //        {
        //            await process.WaitForExitAsync(_ctsConfig.Token);
        //            if (process.ExitCode != 0)
        //            {
        //                throw new Exception($"Error in FS_PROG.exe, ended with exit code {process.ExitCode}");
        //            }
        //            _mainView.StatusTextBoxAppendLine($"FS_PROG.exe finished successfully!");
        //        }
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _mainView.StatusTextBoxAppendLine("Configuration was canceld.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _mainView.StatusTextBoxAppendLine($"Exception: {ex.Message}");
        //        await _sm.Fire(Event.CloseCom);
        //    }
        //    finally
        //    {
        //        _ctsConfig.Dispose();
        //        _ctsConfig = null;
        //    }

        //}

        private async Task<bool> IsPingableAsync(IPAddress address, int numberOfAttempts, CancellationToken token)
        {
            for (int i = 0; i < numberOfAttempts; i++)
            {
                token.ThrowIfCancellationRequested();
                using Ping pinger = new Ping();
                PingReply pingReply = await pinger.SendPingAsync(address, 500);
                if (pingReply.Status == IPStatus.Success)
                {
                    return true;
                }
            }
            return false;
        }

    }
}
