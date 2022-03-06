namespace ProfiConfig.Provider
{
    public interface ITps1UartParser
    {
        Tps1UartParser.ParsingResult Result { get; }

        void Feed(string fromTps1Uart);
    }
}