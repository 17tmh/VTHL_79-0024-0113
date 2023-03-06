using System.Diagnostics.CodeAnalysis;
using ProfiConfig.Common.Model;

namespace ProfiConfig.Common.Handlers
{
    public static class ProfinetHardwareHandler
    {
        private static readonly ProfinetHardware _profinetHardware;
        private static readonly List<ProfinetHardware> _hardware;

        [AllowNull]
        public static ProfinetHardware CurrentHardware { get; private set; }

        static ProfinetHardwareHandler()
        {
            _profinetHardware = new ProfinetHardware(
                "HS4-PROFINET",
                "1",
                "250.01932710",
                "1.7.1.15",
                "Vendor_0x0_Device_0x0_Hardware_0x1config.xml",
                "00_00_01upd.dat",
                "TPS_UpdaterTarget_00_00_01.img",
                "TPS_Target_Release_00_00_01.img"
                );

            _hardware = new List<ProfinetHardware>
            {
                _profinetHardware
            };
        }

        public static ProfinetHardware[] GetAllHardware() => _hardware.ToArray();
        public static void SetCurrentHardware(ProfinetHardware device) => CurrentHardware = device;
    }
}
