namespace ProfiConfig.Services
{
    public interface IMessageBoxDisplayService
    {
        void ShowError(string message);
        void ShowInformation(string message);
    }
}