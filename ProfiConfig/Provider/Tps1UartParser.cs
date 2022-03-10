using System;
using System.Diagnostics;
using ProfiConfig.Utils;
using ProfiConfig.Events;
using System.Threading.Tasks;
using System.Threading;
using ProfiConfig.Exceptions;

namespace ProfiConfig.Provider
{
    public class Tps1UartParser : ITps1UartParser
    {
        public enum ParsingResult
        {
            None,
            Tps1EnteredBootloader,
            Tps1DownloadProgresses,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1SuccessfulConfiguration
        }

        private const int BufferSize = 20;


        private static readonly string _whenEnteredBootloader = "ssibilities.\r\n \n\r\n >";
        private static readonly string _whenDownloadProgresses = "....................";
        private static readonly string _whenExpectsConfiguration = "factory settings...\n";
        private static readonly string _whenExpectsUpdaterImage = " BOOTP request sent\n";
        private static readonly string _whenExpectsTargetImage = "store updater image\n";
        private static readonly string _whenSuccessfulConfiguration = "ng for HOST-CPU...\n\r";

        private ICircularByteBuffer _buffer;

        private object progressLock = new object();

        private TaskCompletionSource _tcsProgress;

        public ParsingResult Result { get; private set; }
        public event EventHandler EventFound;
        public bool progressDetected;

        static Tps1UartParser()
        {
            Debug.Assert(BufferSize == _whenEnteredBootloader.Length);
            Debug.Assert(BufferSize == _whenDownloadProgresses.Length);
            Debug.Assert(BufferSize == _whenExpectsConfiguration.Length);
            Debug.Assert(BufferSize == _whenExpectsUpdaterImage.Length);
            Debug.Assert(BufferSize == _whenExpectsTargetImage.Length);
            Debug.Assert(BufferSize == _whenSuccessfulConfiguration.Length);
        }

        public Tps1UartParser()
        {
            _buffer = new CircularByteBuffer(BufferSize, '-');
            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(OnDataReceived);
        }

        private void OnDataReceived(SerialDataReceivedEvent message)
        {
            _buffer.WriteString(message.Data);
            Result = Parse();
            if (Result != ParsingResult.None)
            {
                if (Result == ParsingResult.Tps1DownloadProgresses)
                {
                    SetProgressFlag();
                    _tcsProgress?.TrySetResult();
                }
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

        public async Task WaitForProgress(int timeout, CancellationToken token)
        {
            try
            {
                _tcsProgress = new TaskCompletionSource();
                using var ctsTimeout = new CancellationTokenSource(timeout);
                using var registration1 = ctsTimeout.Token.Register(
                    () => _tcsProgress.TrySetException(new NoProgressDetectedException("From WaitForProgress")));
                using var registration2 = token.Register(() => _tcsProgress.TrySetCanceled(token));
                await _tcsProgress.Task;
                Debug.WriteLine("WaitForProgress End");
            }
            catch (Exception ex)
            {

                Debug.WriteLine($"WaitForProgress Exception: {ex.Message}");
                throw;
            }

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
