using System.Diagnostics;
using ProfiConfig.Common.Events;
using ProfiConfig.Utils;
using ProfiConfig.Utils.Events;
using ProfiConfig.Utils.Exceptions;

namespace ProfiConfig.Common.Tps1
{
    public class Tps1SerialParser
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

        private const string WhenEnteredBootloader = "ssibilities.\r\n \n\r\n >";
        private const string WhenDownloadProgresses = "....................";
        private const string WhenExpectsConfiguration = "factory settings...\b";
        private const string WhenExpectsUpdaterImage = ": TFTP request sent\n";
        private const string WhenExpectsTargetImage = " store updater image";
        private const string WhenSuccessfulConfiguration = "ng for HOST-CPU...\n\r";

        private readonly IEventAggregator _eventAggregator;
        private readonly CircularByteBuffer _circularBuffer;

        private TaskCompletionSource<bool> _tcsEnterBootloader = new();
        private TaskCompletionSource<bool> _tcsDownloadProgress = new();
        private TaskCompletionSource<bool> _tcsExpectConfiguration = new();
        private TaskCompletionSource<bool> _tcsExpectUpdaterImage = new();
        private TaskCompletionSource<bool> _tcsExpectTargetImage = new();
        private TaskCompletionSource<bool> _tcsSuccessfulConfiguration = new();

        static Tps1SerialParser()
        {
            // Tool noisy, belongs in unit test!
            Debug.Assert(BufferSize == WhenEnteredBootloader.Length);
            Debug.Assert(BufferSize == WhenDownloadProgresses.Length);
            Debug.Assert(BufferSize == WhenExpectsConfiguration.Length);
            Debug.Assert(BufferSize == WhenExpectsUpdaterImage.Length);
            Debug.Assert(BufferSize == WhenExpectsTargetImage.Length);
            Debug.Assert(BufferSize == WhenSuccessfulConfiguration.Length);
        }

        public Tps1SerialParser(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            _eventAggregator.Subscribe<SerialDataReceivedEvent>(OnDataReceived);

            _circularBuffer = new CircularByteBuffer(BufferSize, '-');
        }

        private void OnDataReceived(SerialDataReceivedEvent message)
        {
            _circularBuffer.Write(message.Data);
            Parse();
        }

        private void Parse()
        {
            switch (_circularBuffer.ContentAsString)
            {
                case WhenEnteredBootloader:
                    _tcsEnterBootloader.TrySetResult(true);
                    break;
                case WhenDownloadProgresses:
                    _tcsDownloadProgress.TrySetResult(true);
                    break;
                case WhenExpectsConfiguration:
                    _tcsExpectConfiguration.TrySetResult(true);
                    break;
                case WhenExpectsUpdaterImage:
                    EventAggregator.Instance.Publish(new StatusEvent("Got it!"));
                    _tcsExpectUpdaterImage.TrySetResult(true);
                    break;
                case WhenExpectsTargetImage:
                    _tcsExpectTargetImage.TrySetResult(true);
                    break;
                case WhenSuccessfulConfiguration:
                    _tcsSuccessfulConfiguration.TrySetResult(true);
                    break;
                default:
                    return;
            }

            _circularBuffer.Reset();
        }

        public void StopWaitTps1EnteredBootloader() => _tcsEnterBootloader.TrySetResult(false);
        public void StopWaitTps1DownloadProgresses() => _tcsDownloadProgress.TrySetResult(false);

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

            void onTimeout() => tcs.TrySetException(new TimeoutException());
            void onToken() => tcs.TrySetException(new OperationCanceledException());

            var ctsTimeout = new CancellationTokenSource();
            using var regTimeout = ctsTimeout.Token.Register(onTimeout);
            using var regToken = token.Register(onToken);

            if (timeout >= 0)
                ctsTimeout.CancelAfter(timeout);

            return await tcs.Task;
        }

        private TaskCompletionSource<bool> NewTcs(Tps1WaitState state)
        {
            TaskCompletionSource<bool> tcs = new();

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
    }
}
