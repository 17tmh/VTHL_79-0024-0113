using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Events;
using ProfiConfig.Model;
using ProfiConfig.Properties;
using ProfiConfig.Exceptions;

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


        public async Task SendConfigAsync(int timeout, CancellationToken token)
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

            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, timeoutCts.Token);

            try
            {
                using Process process = Process.Start(info);
                await process.WaitForExitAsync(linkedCts.Token);
                if (process.ExitCode != 0)
                    throw new FsProgExeException(process.ExitCode);
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException && timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else
                    throw;
            }
        }

        public async Task<bool> CanPingTps1Async(CancellationToken token)
        {
            return await IsPingableAsync(_destinationIp, 6, token);
        }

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
