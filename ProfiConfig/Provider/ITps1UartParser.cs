using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ITps1UartParser
    {
        public Tps1UartParser.ParsingResult Result { get; }
        public event EventHandler EventFound;
        bool GetAndResetProgressFlag();

        Task WaitForProgress(int timeout, CancellationToken token);

    }
}