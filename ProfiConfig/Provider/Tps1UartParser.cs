using ProfiConfig.Utils;
using System;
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

        private ISerialProvider _serialProvider;
        private ICircularByteBuffer _buffer;

        private object progressLock = new object();

        public ParsingResult Result { get; private set; }
        public event EventHandler EventFound;
        public bool progressDetected;

        static Tps1UartParser()
        {
            Debug.Assert(BufferSize == _whenDownloadProgresses.Length);
            Debug.Assert(BufferSize == _whenReadyForConfiguration.Length);
            Debug.Assert(BufferSize == _whenReadyForUpdaterImage.Length);
            Debug.Assert(BufferSize == _whenReadyForTargetImage.Length);
            Debug.Assert(BufferSize == _whenModuleConfiguredSuccessfully.Length);
        }

        public Tps1UartParser(ISerialProvider serialProvider)
        {
            _serialProvider = serialProvider;
            _buffer = new CircularByteBuffer(BufferSize, '-');
            _serialProvider.DataReceived += OnDataReceived;
        }

        private void OnDataReceived(object sender, EventArgs e)
        {
            _buffer.WriteString(_serialProvider.Data);
            Result = Parse();

            if(Result != ParsingResult.None)
            {
                if (Result == ParsingResult.Tps1ShowsDownloadProgress)
                    SetProgressFlag();
                else
                    EventFound?.Invoke(this, EventArgs.Empty);
            }
        }

        private ParsingResult Parse()
        {
            string buffer = _buffer.ContentAsString;

            if (ResetBufferIfTrue(buffer.Contains(" >")))
                return ParsingResult.Tps1ExpectsCommand;
            if (ResetBufferIfTrue(buffer == _whenDownloadProgresses))
                return ParsingResult.Tps1ShowsDownloadProgress;
            if (ResetBufferIfTrue(buffer == _whenReadyForConfiguration))
                return ParsingResult.Tps1ExpectsConfiguration;
            if (ResetBufferIfTrue(buffer == _whenReadyForUpdaterImage))
                return ParsingResult.Tps1ExpectsUpdaterImage;
            if (ResetBufferIfTrue(buffer == _whenReadyForTargetImage))
                return ParsingResult.Tps1ExpectsTargetImage;
            if (ResetBufferIfTrue(buffer == _whenModuleConfiguredSuccessfully))
                return ParsingResult.Tps1ShowsSuccessfulConfiguration;

            return ParsingResult.None;
        }

        public bool GetAndResetProgressFlag()
        {
            bool copy;
            lock (progressLock)
            {
                copy = progressDetected;
                progressDetected = false;
            }
            return copy;
        }

        private void SetProgressFlag()
        {
            lock (progressLock)
            {
                progressDetected = true;
            }
        }

        private bool ResetBufferIfTrue(bool value)
        {
            if(value)
            {
                _buffer.Reset();
            }
            return value;
        }
    }
}
