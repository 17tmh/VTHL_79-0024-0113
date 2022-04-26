namespace ProfiConfig.Common
{
    public interface IManufacturerInfoReader
    {
        IEnumerable<IManufacturerInfoReader> GetManufacturerInfos();
    }
}
