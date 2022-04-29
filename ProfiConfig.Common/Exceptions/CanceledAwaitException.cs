namespace ProfiConfig.Common.Exceptions
{
    [Serializable]
    public class CanceledAwaitException : OperationCanceledException
    {
        public Task Task { get; }

        public CanceledAwaitException(Task task, CancellationToken cancellationToken) : base(cancellationToken)
        {
            Task = task;
        }
    }
}