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

namespace ProfiConfig.Services
{
    public class Tps1ConfigService : ITps1ConfigService
    {
        private IPAddress _destinationIp;
        private IPAddress _sourceIp;
        private string _configXmlFilePath;

        public Tps1ConfigService()
        {
            _destinationIp = IPAddress.Parse(Resources.Tps1ConfiguratorDestinationIp);
            _sourceIp = IPAddress.Parse(Resources.Tps1ConfiguratorSourceIp);
        }

        public void ConsumeSelectedDevice()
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
            ProcessStartInfo info = SetUpProcess();

            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, timeoutCts.Token);

            try
            {
                using Process process = Process.Start(info);
                await process.WaitForExitAsync(linkedCts.Token);
                if (process.ExitCode != 0)
                    throw new FsProgExeException(process.ExitCode, $"FsProg ended with error: {process.ExitCode}");
            }
            catch (Exception)
            {
                if (token.IsCancellationRequested)
                    throw new OperationCanceledException("Send configuration cancelled!");
                else if (timeoutCts.IsCancellationRequested)
                    throw new TimeoutException("Send configuration timeout!");
                else
                    throw;
            }
        }

        private ProcessStartInfo SetUpProcess()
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
            return info;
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
