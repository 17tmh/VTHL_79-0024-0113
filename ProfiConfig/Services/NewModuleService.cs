using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Events;
using ProfiConfig.Provider;
using ProfiConfig.View;
using ProfiConfig.Utils;

namespace ProfiConfig.Services
{
    public class NewModuleService
    {
        public enum Mode
        {
            EraseFlash,
            FullInit,
        }

        private readonly ITps1SerialParser _tps1SerialParser;
        private readonly ITps1BootLoaderService _tps1BootLoaderService;
        private readonly ITps1ConfigService _tps1ConfigService;
        private readonly ITps1UpdaterService _tps1UpdaterService;
        private readonly IReportingService _reportingService;

        private object _runLock = new object();
        private CancellationTokenSource _ctsRun = new CancellationTokenSource();
        private TaskCompletionSource _tcsRun = new TaskCompletionSource();

        public NewModuleService(ITps1SerialParser tps1SerialParser,
                                ITps1BootLoaderService tps1BootLoaderService,
                                ITps1ConfigService tps1ConfigService,
                                ITps1UpdaterService tps1UpdaterService,
                                IReportingService reportingService)
        {
            _tps1SerialParser = tps1SerialParser;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;
            _reportingService = reportingService;

            _ctsRun.Dispose();
            _tcsRun.TrySetResult();
        }

        public async Task<bool> TryCancelRun()
        {
            lock(_runLock)
            {
                if(_tcsRun.Task.IsCompleted)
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



        public async Task Run()
        {
            lock(_runLock)
            {
                _ctsRun = new CancellationTokenSource();
                _tcsRun = new TaskCompletionSource();
            }

            try
            {
                Mode mode = new ModeView().GetMode();
                await Launch(_ctsRun.Token);

                Debug.WriteLine("Erase Flash");
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, _ctsRun.Token);
                await Task.Delay(500);
                await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.EraseFlash, 30000, _ctsRun.Token, null);
                await Task.Delay(500);
                await _tps1BootLoaderService.StartDownloadedProgram(100, _ctsRun.Token);

                Debug.WriteLine("Waiting to reenter bootloader.");
                await _tps1SerialParser.WaitTps1EnteredBootloader(15000, _ctsRun.Token);

                if (mode == Mode.EraseFlash)
                    return;

                Debug.WriteLine("Starter");
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, _ctsRun.Token);
                await Task.Delay(500);
                await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.Starter, 30000, _ctsRun.Token, null);
                await Task.Delay(500);
                await _tps1BootLoaderService.StartDownloadedProgram(100, _ctsRun.Token);

                Debug.WriteLine("Waiting for expecting config.");
                await _tps1SerialParser.WaitTps1ExpectsConfiguration(15000, _ctsRun.Token);

                Debug.WriteLine("Send config now!");

                if (await _tps1ConfigService.CanPingTps1Async(_ctsRun.Token))
                {
                    Debug.WriteLine("Can ping Tps1!");
                }
                else
                {
                    throw new Tps1UnreachableException();
                }
                   

            }
            catch (Tps1WaitInterruptedException ex)
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Exception in state {ex.State}"));
            }
            catch (CanceledAwaitException ex)
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Exception in state {ex.GetType()}"));
            }
            finally
            {
                lock(_runLock)
                {
                    _ctsRun.Dispose();
                    _tcsRun.TrySetResult();
                }
            }

        }

        private async Task Launch(CancellationToken token)
        {
            var launcher = new LauncherView();
            var forceStart = launcher.StartByForce();
            var automatic = _tps1SerialParser.WaitTps1EnteredBootloader(-1, token);

            var firstFinished = await Task.WhenAny(forceStart, automatic);
            if(firstFinished == automatic)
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
