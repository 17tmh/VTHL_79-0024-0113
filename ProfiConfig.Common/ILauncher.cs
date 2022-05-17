namespace ProfiConfig.Common
{
    public interface ILauncher
    {
        Task Launch(CancellationToken token);
    }
}
