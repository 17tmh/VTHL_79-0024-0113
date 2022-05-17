namespace ProfiConfig.Common
{
    public interface IMessageBoxDisplayService
    {
        void ShowError(string message);
        void ShowInformation(string message);
    }
}