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
        private readonly Tps1BootLoaderService _tps1BootLoaderService;

        CancellationTokenSource _cts = new CancellationTokenSource();
        TaskCompletionSource<bool> _tcs = new TaskCompletionSource<bool>();

        public NewModuleService(ITps1SerialParser tps1SerialParser, Tps1BootLoaderService tps1BootLoaderService)
        {
            _tps1SerialParser = tps1SerialParser;
            _tps1BootLoaderService = tps1BootLoaderService;

            _cts.Dispose();
        }

        public async Task<bool> TryCancel()
        {
            try
            {
                _tcs = new TaskCompletionSource<bool>();
                _cts.Cancel();
                return await _tcs.Task;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
        }

        public async Task Start()
        {
            try
            {
                _cts = new CancellationTokenSource();

                Mode mode = new ModeView().GetMode();
                await Launch(_cts.Token);

                Debug.WriteLine("Erase Flash");
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, _cts.Token);
                await Task.Delay(500);
                await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.EraseFlash, 30000, _cts.Token, null);
                await Task.Delay(500);
                await _tps1BootLoaderService.StartDownloadedProgram(100, _cts.Token);

                Debug.WriteLine("Waiting to renter bootloader.");
                await _tps1SerialParser.WaitTps1EnteredBootloader(15000, _cts.Token);

                if (mode == Mode.EraseFlash)
                    return;

                Debug.WriteLine("Starter");
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, _cts.Token);
                await Task.Delay(500);
                await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.Starter, 30000, _cts.Token, null);
                await Task.Delay(500);
                await _tps1BootLoaderService.StartDownloadedProgram(100, _cts.Token);

                Debug.WriteLine("Waiting for expecting config.");
                await _tps1SerialParser.WaitTps1ExpectsConfiguration(15000, _cts.Token);

                Debug.WriteLine("Send config now!");

            }
            catch (Tps1WaitInterruptedException ex)
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Exception in state {ex.State}"));
            }
            catch (WithCancellationException ex)
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Exception in state {ex.GetType()}"));
            }
            finally
            {
                _cts.Dispose();
                _tcs.TrySetResult(true);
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
