using System.Diagnostics;
using ProfiConfig.Common.Tps1;
using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.UiServices
{
    internal class LauncherService : ILauncher
    {
        private readonly Tps1SerialParser _tps1SerialParser;

        public LauncherService(Tps1SerialParser tps1SerialParser)
        {
            _tps1SerialParser = tps1SerialParser;
        }

        public async Task Launch(CancellationToken token)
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
