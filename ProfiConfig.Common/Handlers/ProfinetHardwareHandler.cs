using ProfiConfig.Common.Model;
using System.Diagnostics.CodeAnalysis;

namespace ProfiConfig.Common.Handlers
{
    public static class ProfinetHardwareHandler
    {
        private static readonly ProfinetHardware _profinetDevice_0x0584_0x0010;
        private static readonly List<ProfinetHardware> _devices;

        [AllowNull]
        public static ProfinetHardware CurrentDevice { get; private set; }

        static ProfinetHardwareHandler()
        {
            _profinetDevice_0x0584_0x0010 = new ProfinetHardware(  // TODO: Name macht keinen Sinn mehr
                "HS4-PROFINET",
                "250.01932710",
                "1.7.1.15",
                "Vendor_0x0_Device_0x0_Hardware_0x1config.xml",
                "00_00_01upd.dat",
                "TPS_UpdaterTarget_00_00_01.img",
                "TPS_Target_Release_00_00_01.img"
                );

            _devices = new List<ProfinetHardware>
            {
                _profinetDevice_0x0584_0x0010
            };
        }

        public static ProfinetHardware[] GetAllDevices() => _devices.ToArray();
        public static void SetCurrentDevice(ProfinetHardware device) => CurrentDevice = device;
    }
}
