using System;
using System.Diagnostics;
using ProfiConfig.Utils;
using ProfiConfig.Events;
using System.Threading.Tasks;
using System.Threading;
using ProfiConfig.Exceptions;

namespace ProfiConfig.Provider
{
    public enum Tps1WaitState
    {
        EnterBootloader,
        DownloadProgress,
        ExpectConfiguration,
        ExpectUpdaterImage,
        ExpectTargetImage,
        SuccessfulConfiguration,
    }

    public class Tps1SerialParser : ITps1SerialParser
    {
        private const int BufferSize = 20;
        private const string _whenEnteredBootloader = "ssibilities.\r\n \n\r\n >";
        private const string _whenDownloadProgresses = "....................";
        private const string _whenExpectsConfiguration = "factory settings...\n";
        private const string _whenExpectsUpdaterImage = " BOOTP request sent\n";
        private const string _whenExpectsTargetImage = "store updater image\n";
        private const string _whenSuccessfulConfiguration = "ng for HOST-CPU...\n\r";

        private ICircularByteBuffer _buffer;

        private TaskCompletionSource _tcsEnterBootloader = new TaskCompletionSource();
        private TaskCompletionSource _tcsDownloadProgress = new TaskCompletionSource();
        private TaskCompletionSource _tcsExpectConfiguration = new TaskCompletionSource();
        private TaskCompletionSource _tcsExpectUpdaterImage = new TaskCompletionSource();
        private TaskCompletionSource _tcsExpectTargetImage = new TaskCompletionSource();
        private TaskCompletionSource _tcsSuccessfulConfiguration = new TaskCompletionSource();

        static Tps1SerialParser()
        {
            Debug.Assert(BufferSize == _whenEnteredBootloader.Length);
            Debug.Assert(BufferSize == _whenDownloadProgresses.Length);
            Debug.Assert(BufferSize == _whenExpectsConfiguration.Length);
            Debug.Assert(BufferSize == _whenExpectsUpdaterImage.Length);
            Debug.Assert(BufferSize == _whenExpectsTargetImage.Length);
            Debug.Assert(BufferSize == _whenSuccessfulConfiguration.Length);
        }

        public Tps1SerialParser()
        {
            _buffer = new CircularByteBuffer(BufferSize, '-');
            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(OnDataReceived);
        }

        private void OnDataReceived(SerialDataReceivedEvent message)
        {
            _buffer.WriteString(message.Data);
            Parse();
        }

        private void Parse()
        {
            string buffer = _buffer.ContentAsString;

            if (ResetBufferIfTrue(buffer == _whenEnteredBootloader))
                _tcsEnterBootloader.TrySetResult();
            else if (ResetBufferIfTrue(buffer == _whenDownloadProgresses))
                _tcsDownloadProgress.TrySetResult();
            else if (ResetBufferIfTrue(buffer == _whenExpectsConfiguration))
                _tcsExpectConfiguration.TrySetResult();
            else if (ResetBufferIfTrue(buffer == _whenExpectsUpdaterImage))
                _tcsExpectUpdaterImage.TrySetResult();
            else if (ResetBufferIfTrue(buffer == _whenExpectsTargetImage))
                _tcsExpectTargetImage.TrySetResult();
            else if (ResetBufferIfTrue(buffer == _whenSuccessfulConfiguration))
                _tcsSuccessfulConfiguration.TrySetResult();
        }

        public async Task WaitTps1EnteredBootloader(int timeout, CancellationToken token)
        {
            await Wait(Tps1WaitState.EnterBootloader, timeout, token);
        }

        public async Task WaitTps1DownloadProgresses(int timeout, CancellationToken token)
        {
            await Wait(Tps1WaitState.DownloadProgress, timeout, token);
        }

        public async Task WaitTps1ExpectsConfiguration(int timeout, CancellationToken token)
        {
            await Wait(Tps1WaitState.ExpectConfiguration, timeout, token);
        }

        public async Task WaitTps1ExpectsUpdaterImage(int timeout, CancellationToken token)
        {
            await Wait(Tps1WaitState.ExpectUpdaterImage, timeout, token);
        }

        public async Task WaitTps1ExpectsTargetImage(int timeout, CancellationToken token)
        {
            await Wait(Tps1WaitState.ExpectTargetImage, timeout, token);
        }

        public async Task WaitTps1SuccessfulConfiguration(int timeout, CancellationToken token)
        {
            await Wait(Tps1WaitState.SuccessfulConfiguration, timeout, token);
        }

        private async Task Wait(Tps1WaitState state, int timeout, CancellationToken token)
        {
            TaskCompletionSource tcs = NewTcs(state);
            Debug.Assert(tcs == _tcsEnterBootloader);

            Action onTimeout = () => tcs.TrySetException(new Tps1TimeoutException(state));
            Action onToken = () => tcs.TrySetException(new Tps1WaitInterruptedException(state));

            var ctsTimeout = new CancellationTokenSource();
            using var regTimeout = ctsTimeout.Token.Register(onTimeout);
            using var regToken = token.Register(onToken);

            if (timeout > 0)
            {
                ctsTimeout.CancelAfter(timeout);
            }
            await tcs.Task;
        }

        private TaskCompletionSource NewTcs(Tps1WaitState state)
        {
            TaskCompletionSource tcs = new TaskCompletionSource();

            switch (state)
            {
                case Tps1WaitState.EnterBootloader:
                    _tcsEnterBootloader = tcs;
                    break;
                case Tps1WaitState.DownloadProgress:
                    _tcsDownloadProgress = tcs;
                    break;
                case Tps1WaitState.ExpectConfiguration:
                    _tcsExpectConfiguration = tcs;
                    break;
                case Tps1WaitState.ExpectUpdaterImage:
                    _tcsExpectUpdaterImage = tcs;
                    break;
                case Tps1WaitState.ExpectTargetImage:
                    _tcsExpectTargetImage = tcs;
                    break;
                case Tps1WaitState.SuccessfulConfiguration:
                    _tcsSuccessfulConfiguration = tcs;
                    break;
                default:
                    throw new ReachedUnreachableCodeException();
            }

            return tcs;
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
