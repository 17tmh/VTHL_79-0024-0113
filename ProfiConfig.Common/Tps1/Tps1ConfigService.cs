using ProfiConfig.Common.Handlers;
using ProfiConfig.Common.Services;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;

namespace ProfiConfig.Common.Tps1
{
    public class Tps1ConfigService
    {
        private readonly IPAddress _destinationIp;
        private readonly IPAddress _sourceIp;
        private string _configXmlFilePath = string.Empty;

        private readonly ReportingService _reportingService;

        public Tps1ConfigService(ReportingService reportingService)
        {
            _reportingService = reportingService;

            _destinationIp = IPAddress.Parse(Properties.Resources.Tps1ConfiguratorDestinationIp);
            _sourceIp = IPAddress.Parse(Properties.Resources.Tps1ConfiguratorSourceIp);
        }

        public void ProcessSelectedDevice()
        {
            _configXmlFilePath = Properties.Resources.ConfigDataDirectory + ProfinetDeviceHandler.CurrentDevice.ConfigXmlFile;
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_configXmlFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n\r\n" +
                                                $"{_configXmlFilePath}\r\n\r\n" +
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
                using Process? process = Process.Start(info);
                if (process == null)
                    throw new Tps1Exception("Could not start FsProg.exe.");
                await process.WaitForExitAsync(linkedCts.Token);
                if (process.ExitCode != 0)
                    throw new Tps1Exception($"FsProg.exe ended with error: {process.ExitCode}");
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
            ProcessStartInfo info = new();
            info.FileName = CurrentSettingsHandler.CurrentSettings.FsprogExePath;
            info.ArgumentList.Add(_configXmlFilePath);
            info.ArgumentList.Add(_destinationIp.ToString());
            info.ArgumentList.Add(_sourceIp.ToString());
            info.ArgumentList.Add(_reportingService.CurrentModuleReport.MacAddressPort1.ToStringNoSeperator());
            info.ArgumentList.Add(_reportingService.CurrentModuleReport.MacAddressPort2.ToStringNoSeperator());
            info.ArgumentList.Add(_reportingService.CurrentModuleReport.MacAddressEthernet.ToStringNoSeperator());
            info.ArgumentList.Add(_reportingService.CurrentModuleReport.SerialNumber.ToString());
            return info;
        }

        public async Task<bool> CanPingTps1Async(CancellationToken token)
        {
            return await IsPingableAsync(_destinationIp, 6, token);
        }

        private static async Task<bool> IsPingableAsync(IPAddress address, int numberOfAttempts, CancellationToken token)
        {
            for (int i = 0; i < numberOfAttempts; i++)
            {
                token.ThrowIfCancellationRequested();
                using Ping pinger = new();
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
