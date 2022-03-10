using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ITps1SerialParser
    {
        event EventHandler Tps1EnteredBootloader;
        event EventHandler Tps1DownloadProgresses;
        event EventHandler Tps1ExpectsConfiguration;
        event EventHandler Tps1ExpectsUpdaterImage;
        event EventHandler Tps1ExpectsTargetImage;
        event EventHandler Tps1SuccessfulConfiguration;

        //public Tps1UartParser.ParsingResult Result { get; }
        //public event EventHandler EventFound;
        //bool GetAndResetProgressFlag();

        //Task WaitForProgress(int timeout, CancellationToken token);
    }
}