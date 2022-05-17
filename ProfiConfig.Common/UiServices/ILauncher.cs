namespace ProfiConfig.Common.UiServices
{
    public interface ILauncher
    {
        Task Launch(CancellationToken token);
    }
}
