using ProfiConfig.Common;
using ProfiConfig.Common.Events;
using ProfiConfig.Common.Handlers;
using ProfiConfig.WinForms.Tps1;
using ProfiConfig.WinForms.View;
using System.Diagnostics;

namespace ProfiConfig.WinForms.Services
{
    public class NewModuleService
    {

        private readonly Tps1SerialParser _tps1SerialParser;
        private readonly Tps1BootLoaderService _tps1BootLoaderService;
        private readonly Tps1ConfigService _tps1ConfigService;
        private readonly Tps1UpdaterService _tps1UpdaterService;
        private readonly ReportingService _reportingService;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly IGetNewModuleModeService _getNewModuleModeService;
        private readonly IModuleReportVisualizer _moduleReportVisualizer;

        private readonly object _runLock = new();
        private CancellationTokenSource _ctsRun = new();
        private TaskCompletionSource _tcsRun = new();

        public NewModuleService(Tps1SerialParser tps1SerialParser,
                                Tps1BootLoaderService tps1BootLoaderService,
                                Tps1ConfigService tps1ConfigService,
                                Tps1UpdaterService tps1UpdaterService,
                                ReportingService reportingService,
                                IMessageBoxDisplayService messageBoxDisplayService,
                                IGetNewModuleModeService getNewModuleModeService,
                                IModuleReportVisualizer moduleReportVisualizer)
        {
            _tps1SerialParser = tps1SerialParser;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;
            _reportingService = reportingService;
            _messageBoxDisplayService = messageBoxDisplayService;
            _getNewModuleModeService = getNewModuleModeService;
            _moduleReportVisualizer = moduleReportVisualizer;

            _ctsRun.Dispose();
            _tcsRun.TrySetResult();
        }

        public async Task Run()
        {
            lock (_runLock)
            {
                _ctsRun = new CancellationTokenSource();
                _tcsRun = new TaskCompletionSource();
            }

            try
            {
                NewModuleMode mode = _getNewModuleModeService.GetMode();
                EventAggregator.Instance.Publish(new LogInfoEvent($"Selected Mode: {mode}"));
                if (mode == NewModuleMode.FullInit)
                {
                    CurrentSettingsHandler.ValidateSerialLeft();
                    _reportingService.GenerateCurrentModuleReport();

                    if (!_moduleReportVisualizer.ShowModuleReport(_reportingService.CurrentModuleReport.ToJson()))
                        return;
                }

                await Launch(_ctsRun.Token);
                Application.UseWaitCursor = true;
                await EraseFlash(_ctsRun.Token);

                if (mode == NewModuleMode.EraseFlash)
                {
                    _messageBoxDisplayService.ShowInformation("Erase Flash successfully completed!");
                    return;
                }

                await Starter(_ctsRun.Token);
                await Config(_ctsRun.Token);
                await SendUpdater(_ctsRun.Token);
                await SendTarget(_ctsRun.Token);
                WriteReports();
                UpdateSetting();
                _messageBoxDisplayService.ShowInformation($"Full Init successfully completed!\r\n" +
                                                          $"Used serial number: {_reportingService.CurrentModuleReport.SerialNumber.ToInt()}");
            }
            finally
            {
                _tps1UpdaterService.DeleteControlFile();

                lock (_runLock)
                {
                    _ctsRun.Dispose();
                    _tcsRun.TrySetResult();
                }
                Application.UseWaitCursor = false;
            }

        }

        public async Task<bool> TryCancelRun()
        {
            lock (_runLock)
            {
                if (_tcsRun.Task.IsCompleted)
                {
                    return false;
                }
                else
                {
                    _ctsRun.Cancel();
                }
            }
            await _tcsRun.Task;
            return true;
        }

        private void UpdateSetting()
        {
            CurrentSettingsHandler.Update(_reportingService.CurrentModuleReport.TimestampInit);
            CurrentSettingsHandler.Write(Common.Properties.Resources.ProfiConfigSettingsFile);
        }

        private void WriteReports()
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Success! Writing reports and updating settings."));
            _reportingService.UpdateOrderReport();
            _reportingService.WriteModuleReport();
        }

        private async Task SendTarget(CancellationToken token)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Create file for target."));
            await _tps1UpdaterService.WriteControlFileAsync(Tps1UpdaterSelector.Target, token);
            await _tps1SerialParser.WaitTps1SuccessfulConfiguration(20000, token);
        }

        private async Task SendUpdater(CancellationToken token)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Create file for updater."));
            await _tps1UpdaterService.WriteControlFileAsync(Tps1UpdaterSelector.Updater, token);
            await _tps1SerialParser.WaitTps1ExpectsTargetImage(20000, token);
        }

        private async Task Config(CancellationToken token)
        {
            if (await _tps1ConfigService.CanPingTps1Async(token))
                EventAggregator.Instance.Publish(new LogInfoEvent("Can ping Tps1! Sending configuration now."));
            else
                throw new Tps1Exception("Cannot ping Tps1!");

            await _tps1ConfigService.SendConfigAsync(20000, token);
            await _tps1SerialParser.WaitTps1ExpectsUpdaterImage(20000, token);
            EventAggregator.Instance.Publish(new LogInfoEvent("Configuration success!"));
        }

        private async Task Starter(CancellationToken token)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Download and execute \"Starter\"."));
            await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, token);
            await Task.Delay(500, CancellationToken.None);
            await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.Starter, 30000, null, token);
            await Task.Delay(500, CancellationToken.None);
            await _tps1BootLoaderService.StartDownloadedProgram(100, token);
            EventAggregator.Instance.Publish(new LogInfoEvent("Waiting until Tps1 is ready for configuration."));
            await _tps1SerialParser.WaitTps1ExpectsConfiguration(15000, token);
        }

        private async Task EraseFlash(CancellationToken token)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent("Download and execute \"EraseFlash\"."));
            await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, token);
            await Task.Delay(500, CancellationToken.None);
            await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.EraseFlash, 30000, null, token);
            await Task.Delay(500, CancellationToken.None);
            await _tps1BootLoaderService.StartDownloadedProgram(100, token);
            EventAggregator.Instance.Publish(new LogInfoEvent("Waiting to reenter bootloader."));
            await _tps1SerialParser.WaitTps1EnteredBootloader(15000, token);
        }

        private async Task Launch(CancellationToken token)
        {
            var launcher = new LauncherView();
            var forceStart = launcher.StartByForce();
            var automatic = _tps1SerialParser.WaitTps1EnteredBootloader(-1, token);

            if (automatic == await Task.WhenAny(forceStart, automatic))
            {
                launcher.Abort();
                bool forceStartResult = await forceStart;
                bool automaticResult = await automatic;

                Debug.Assert(forceStartResult == false);
                Debug.Assert(automaticResult == true);
            }
            else
            {
                _tps1SerialParser.StopWaitTps1EnteredBootloader();
                bool forceStartResult = await forceStart;
                bool automaticResult = await automatic;

                Debug.Assert(forceStartResult == true);
                Debug.Assert(automaticResult == false);
            }
        }
    }
}
