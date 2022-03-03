namespace ProfiConfig.BusinessLogic
{
    public interface IMessageBoxDisplayService
    {
        void ShowError(string message);
        void ShowInformation(string message);
    }
}