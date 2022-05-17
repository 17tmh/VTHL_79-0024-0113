namespace ProfiConfig.Common.UiServices
{
    public interface IMessageBoxDisplayService
    {
        void ShowError(string message);
        void ShowInformation(string message);
    }
}