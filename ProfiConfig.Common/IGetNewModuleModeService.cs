namespace ProfiConfig.Common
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
