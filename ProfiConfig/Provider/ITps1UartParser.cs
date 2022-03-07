using System;

namespace ProfiConfig.Provider
{
    public interface ITps1UartParser
    {
        public Tps1UartParser.ParsingResult Result { get; }
        public event EventHandler EventFound;
        bool GetAndResetProgressFlag();
    }
}