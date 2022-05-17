namespace ProfiConfig.Common.UiServices
{
    public enum NewModuleMode
    {
        EraseFlash,
        FullInit,
    }

    public interface IGetNewModuleModeService
    {
        NewModuleMode GetMode();
    }
}
