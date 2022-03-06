using ProfiConfig.Utils;
using System.Diagnostics;

namespace ProfiConfig.Provider
{
    public class Tps1UartParser : ITps1UartParser
    {
        public enum ParsingResult
        {
            None,
            Tps1ExpectsCommand,
            Tps1ShowsDownloadProgress,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1ShowsSuccessfulConfiguration
        }

        private const int BufferSize = 20;

        private static readonly string _whenDownloadProgresses = new string('.', BufferSize);
        private static readonly string _whenReadyForConfiguration = "factory settings...\n";
        private static readonly string _whenReadyForUpdaterImage = " BOOTP request sent\n";
        private static readonly string _whenReadyForTargetImage = "store updater image\n";
        private static readonly string _whenModuleConfiguredSuccessfully = "ng for HOST-CPU...\n\r";

        private ICircularByteBuffer _buffer;

        static Tps1UartParser()
        {
            Debug.Assert(BufferSize == _whenDownloadProgresses.Length);
            Debug.Assert(BufferSize == _whenReadyForConfiguration.Length);
            Debug.Assert(BufferSize == _whenReadyForUpdaterImage.Length);
            Debug.Assert(BufferSize == _whenReadyForTargetImage.Length);
            Debug.Assert(BufferSize == _whenModuleConfiguredSuccessfully.Length);
        }

        public ParsingResult Result { get { return Parse(); } }

        public Tps1UartParser()
        {
            _buffer = new CircularByteBuffer(BufferSize, '-');
        }

        public void Feed(string fromTps1Uart) => _buffer.WriteString(fromTps1Uart);

        private ParsingResult Parse()
        {
            string buffer = _buffer.ContentAsString;

            if (ResetIfTrue(buffer.Contains(" >")))                
                return ParsingResult.Tps1ExpectsCommand;
            if (ResetIfTrue(buffer == _whenDownloadProgresses))    
                return ParsingResult.Tps1ShowsDownloadProgress;
            if (ResetIfTrue(buffer == _whenReadyForConfiguration)) 
                return ParsingResult.Tps1ExpectsConfiguration;
            if (ResetIfTrue(buffer == _whenReadyForUpdaterImage))
                return ParsingResult.Tps1ExpectsUpdaterImage;
            if (ResetIfTrue(buffer == _whenReadyForTargetImage))
                return ParsingResult.Tps1ExpectsTargetImage;
            if (ResetIfTrue(buffer == _whenModuleConfiguredSuccessfully))
                return ParsingResult.Tps1ShowsSuccessfulConfiguration;

            return ParsingResult.None;
        }

        private bool ResetIfTrue(bool value)
        {
            if(value)
            {
                _buffer.Reset();
            }
            return value;
        }
    }
}
