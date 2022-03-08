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
            Tps1EnteredBootloader,
            Tps1DownloadProgresses,
            Tps1FinishedDownload,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1SuccessfulConfiguration
        }

        private const int BufferSize = 20;


        private static readonly string _whenEnteredBootloader = "ssibilities.\r\n \n\r\n >";
        private static readonly string _whenDownloadProgresses = "....................";
        private static readonly string _whenFinishedDownload = "eturn key !!\r\n \n\r\n >";
        private static readonly string _whenExpectsConfiguration = "factory settings...\n";
        private static readonly string _whenExpectsUpdaterImage = " BOOTP request sent\n";
        private static readonly string _whenExpectsTargetImage = "store updater image\n";
        private static readonly string _whenSuccessfulConfiguration = "ng for HOST-CPU...\n\r";

        private ISerialProvider _serialProvider;
        private ICircularByteBuffer _buffer;

        private object progressLock = new object();

        public ParsingResult Result { get; private set; }
        public event EventHandler EventFound;
        public bool progressDetected;

        static Tps1UartParser()
        {
            Debug.Assert(BufferSize == _whenEnteredBootloader.Length);
            Debug.Assert(BufferSize == _whenDownloadProgresses.Length);
            Debug.Assert(BufferSize == _whenFinishedDownload.Length);
            Debug.Assert(BufferSize == _whenExpectsConfiguration.Length);
            Debug.Assert(BufferSize == _whenExpectsUpdaterImage.Length);
            Debug.Assert(BufferSize == _whenExpectsTargetImage.Length);
            Debug.Assert(BufferSize == _whenSuccessfulConfiguration.Length);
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
                if (Result == ParsingResult.Tps1DownloadProgresses)
                    SetProgressFlag();
                else
                    EventFound?.Invoke(this, EventArgs.Empty);
            }
        }

        private ParsingResult Parse()
        {
            string buffer = _buffer.ContentAsString;

            if (ResetBufferIfTrue(buffer == _whenEnteredBootloader))
                return ParsingResult.Tps1EnteredBootloader;
            if (ResetBufferIfTrue(buffer == _whenDownloadProgresses))
                return ParsingResult.Tps1DownloadProgresses;
            if (ResetBufferIfTrue(buffer == _whenFinishedDownload))
                return ParsingResult.Tps1FinishedDownload;
            if (ResetBufferIfTrue(buffer == _whenExpectsConfiguration))
                return ParsingResult.Tps1ExpectsConfiguration;
            if (ResetBufferIfTrue(buffer == _whenExpectsUpdaterImage))
                return ParsingResult.Tps1ExpectsUpdaterImage;
            if (ResetBufferIfTrue(buffer == _whenExpectsTargetImage))
                return ParsingResult.Tps1ExpectsTargetImage;
            if (ResetBufferIfTrue(buffer == _whenSuccessfulConfiguration))
                return ParsingResult.Tps1SuccessfulConfiguration;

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
