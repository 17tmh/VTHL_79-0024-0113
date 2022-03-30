using System;
using System.Diagnostics;
using ProfiConfig.Utils;
using ProfiConfig.Events;
using System.Threading.Tasks;
using System.Threading;

namespace ProfiConfig.Provider
{ 
    public class Tps1SerialParser : ITps1SerialParser
    {
        private enum Tps1WaitState
        {
            EnterBootloader,
            DownloadProgress,
            ExpectConfiguration,
            ExpectUpdaterImage,
            ExpectTargetImage,
            SuccessfulConfiguration,
        }

        private const int BufferSize = 20;
        private const string _whenEnteredBootloader = "ssibilities.\r\n \n\r\n >";
        private const string _whenDownloadProgresses = "....................";
        private const string _whenExpectsConfiguration = "factory settings...\n";
        private const string _whenExpectsUpdaterImage = " BOOTP request sent\n";
        private const string _whenExpectsTargetImage = "store updater image\n";
        private const string _whenSuccessfulConfiguration = "ng for HOST-CPU...\n\r";

        private ICircularByteBuffer _circularBuffer;

        private TaskCompletionSource<bool> _tcsEnterBootloader = new TaskCompletionSource<bool>();
        private TaskCompletionSource<bool> _tcsDownloadProgress = new TaskCompletionSource<bool>();
        private TaskCompletionSource<bool> _tcsExpectConfiguration = new TaskCompletionSource<bool>();
        private TaskCompletionSource<bool> _tcsExpectUpdaterImage = new TaskCompletionSource<bool>();
        private TaskCompletionSource<bool> _tcsExpectTargetImage = new TaskCompletionSource<bool>();
        private TaskCompletionSource<bool> _tcsSuccessfulConfiguration = new TaskCompletionSource<bool>();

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
            _circularBuffer = new CircularByteBuffer(BufferSize, '-');
            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(OnDataReceived);
        }

        private void OnDataReceived(SerialDataReceivedEvent message)
        {
            _circularBuffer.WriteString(message.Data);
            Parse();
        }

        private void Parse()
        {
            string buffer = _circularBuffer.ContentAsString;

            if (ResetBufferIfTrue(buffer == _whenEnteredBootloader))
                _tcsEnterBootloader.TrySetResult(true);
            else if (ResetBufferIfTrue(buffer == _whenDownloadProgresses))
                _tcsDownloadProgress.TrySetResult(true);
            else if (ResetBufferIfTrue(buffer == _whenExpectsConfiguration))
                _tcsExpectConfiguration.TrySetResult(true);
            else if (ResetBufferIfTrue(buffer == _whenExpectsUpdaterImage))
                _tcsExpectUpdaterImage.TrySetResult(true);
            else if (ResetBufferIfTrue(buffer == _whenExpectsTargetImage))
                _tcsExpectTargetImage.TrySetResult(true);
            else if (ResetBufferIfTrue(buffer == _whenSuccessfulConfiguration))
                _tcsSuccessfulConfiguration.TrySetResult(true);
        }

        public void StopWaitTps1EnteredBootloader() => _tcsEnterBootloader.TrySetResult(false);
        public void StopWaitTps1DownloadProgresses() => _tcsDownloadProgress.TrySetResult(false);
        public void StopWaitTps1ExpectsConfiguration() => _tcsExpectConfiguration.TrySetResult(false);
        public void StopWaitTps1ExpectsUpdaterImage() => _tcsExpectUpdaterImage.TrySetResult(false);
        public void StopWaitTps1ExpectsTargetImage() => _tcsExpectTargetImage.TrySetResult(false);
        public void StopWaitTps1SuccessfulConfiguration() => _tcsSuccessfulConfiguration.TrySetResult(false);


        public async Task<bool> WaitTps1EnteredBootloader(int timeout, CancellationToken token)
        {
            return await Wait(Tps1WaitState.EnterBootloader, timeout, token);
        }

        public async Task<bool> WaitTps1DownloadProgresses(int timeout, CancellationToken token)
        {
            return await Wait(Tps1WaitState.DownloadProgress, timeout, token);
        }

        public async Task<bool> WaitTps1ExpectsConfiguration(int timeout, CancellationToken token)
        {
            return await Wait(Tps1WaitState.ExpectConfiguration, timeout, token);
        }

        public async Task<bool> WaitTps1ExpectsUpdaterImage(int timeout, CancellationToken token)
        {
            return await Wait(Tps1WaitState.ExpectUpdaterImage, timeout, token);
        }

        public async Task<bool> WaitTps1ExpectsTargetImage(int timeout, CancellationToken token)
        {
            return await Wait(Tps1WaitState.ExpectTargetImage, timeout, token);
        }

        public async Task<bool> WaitTps1SuccessfulConfiguration(int timeout, CancellationToken token)
        {
            return await Wait(Tps1WaitState.SuccessfulConfiguration, timeout, token);
        }

        private async Task<bool> Wait(Tps1WaitState state, int timeout, CancellationToken token)
        {
            TaskCompletionSource<bool> tcs = NewTcs(state);

            Action onTimeout = () => tcs.TrySetException(new TimeoutException());
            Action onToken = () => tcs.TrySetException(new OperationCanceledException());

            var ctsTimeout = new CancellationTokenSource();
            using var regTimeout = ctsTimeout.Token.Register(onTimeout);
            using var regToken = token.Register(onToken);

            if (timeout >= 0)
            {
                ctsTimeout.CancelAfter(timeout);
            }

            return await tcs.Task;
        }

        private TaskCompletionSource<bool> NewTcs(Tps1WaitState state)
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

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
                    throw new UnreachableCodeException();
            }

            return tcs;
        }


        private bool ResetBufferIfTrue(bool value)
        {
            if(value)
            {
                _circularBuffer.Reset();
            }
            return value;
        }
    }
}
