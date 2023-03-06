using System.Diagnostics.CodeAnalysis;
using ProfiConfig.Common.Model;

namespace ProfiConfig.Common.Handlers
{
    public static class ProfinetHardwareHandler
    {
        private static readonly ProfinetHardware _profinetHardwareV1;
        private static readonly ProfinetHardware _profinetHardwareV2;
        private static readonly List<ProfinetHardware> _hardware;

        [AllowNull]
        public static ProfinetHardware CurrentHardware { get; private set; }

        static ProfinetHardwareHandler()
        {
            _profinetHardwareV1 = new ProfinetHardware(
                "HS4-PROFINET",
                "1",
                "250.01932710",
                "1.7.1.15",
                "Vendor_0x0_Device_0x0_Hardware_0x1config.xml",
                "00_00_01upd.dat",
                "TPS_UpdaterTarget_00_00_01.img",
                "TPS_Target_Release_00_00_01.img"
                );

            _profinetHardwareV2 = new ProfinetHardware(
               "HS4-PROFINET",
               "2",
               "250.01932710",
               "1.7.1.15",
               "Vendor_0x0_Device_0x0_Hardware_0x2config.xml",
               "00_00_02upd.dat",
               "TPS_UpdaterTarget_00_00_02.img",
               "TPS_Target_Release_00_00_02.img"
               );

            _hardware = new List<ProfinetHardware>
            {
                _profinetHardwareV2,
                _profinetHardwareV1
            };
        }

        public static ProfinetHardware[] GetAllHardware() => _hardware.ToArray();
        public static void SetCurrentHardware(ProfinetHardware device) => CurrentHardware = device;
    }
}
