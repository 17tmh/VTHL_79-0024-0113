namespace ProfiConfig.Provider
{
    public interface ITps1UartParser
    {
        Tps1UartParser.ParsingResult Parse();
        void Feed(string fromTps1Uart);
    }
}