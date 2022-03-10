using System;
using System.Diagnostics;
using ProfiConfig.Utils;
using ProfiConfig.Events;

namespace ProfiConfig.Provider
{
    public class Tps1SerialParser : ITps1SerialParser
    {
        private const int BufferSize = 20;

        private static readonly string _whenEnteredBootloader = "ssibilities.\r\n \n\r\n >";
        private static readonly string _whenDownloadProgresses = "....................";
        private static readonly string _whenExpectsConfiguration = "factory settings...\n";
        private static readonly string _whenExpectsUpdaterImage = " BOOTP request sent\n";
        private static readonly string _whenExpectsTargetImage = "store updater image\n";
        private static readonly string _whenSuccessfulConfiguration = "ng for HOST-CPU...\n\r";

        private ICircularByteBuffer _buffer;

        public event EventHandler Tps1EnteredBootloader;
        public event EventHandler Tps1DownloadProgresses;
        public event EventHandler Tps1ExpectsConfiguration;
        public event EventHandler Tps1ExpectsUpdaterImage;
        public event EventHandler Tps1ExpectsTargetImage;
        public event EventHandler Tps1SuccessfulConfiguration;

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
                Tps1EnteredBootloader?.Invoke(this, EventArgs.Empty);
            else if (ResetBufferIfTrue(buffer == _whenDownloadProgresses))
                Tps1DownloadProgresses?.Invoke(this, EventArgs.Empty);
            else if (ResetBufferIfTrue(buffer == _whenExpectsConfiguration))
                Tps1ExpectsConfiguration?.Invoke(this, EventArgs.Empty);
            else if (ResetBufferIfTrue(buffer == _whenExpectsUpdaterImage))
                Tps1ExpectsUpdaterImage?.Invoke(this, EventArgs.Empty);
            else if (ResetBufferIfTrue(buffer == _whenExpectsTargetImage))
                Tps1ExpectsTargetImage?.Invoke(this, EventArgs.Empty);
            else if (ResetBufferIfTrue(buffer == _whenSuccessfulConfiguration))
                Tps1SuccessfulConfiguration?.Invoke(this, EventArgs.Empty);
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
