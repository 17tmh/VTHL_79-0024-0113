using ProfiConfig.Common.Model;
using System.Diagnostics.CodeAnalysis;

namespace ProfiConfig.Common.Handlers
{
    public static class ProfinetDeviceHandler
    {
        private static readonly ProfinetDevice _profinetDevice_0x0584_0x0010;
        private static readonly List<ProfinetDevice> _devices;

        [AllowNull]
        public static ProfinetDevice CurrentDevice { get; private set; }

        static ProfinetDeviceHandler()
        {
            _profinetDevice_0x0584_0x0010 = new ProfinetDevice(  // TODO: Name macht keinen Sinn mehr
                "HS4-PROFINET",
                "250.01932710",
                "1.7.1.15",
                new ProfinetId(0x0584),      // TODO: muss raus
                new ProfinetId(0x0010),      // TODO: muss raus
                "GSDML-V2.32-Voith_VTHL_0x0584-HS4_Profinet_0x0010-20201010.xml", // TODO: muss raus
                "Vendor_0x0_Device_0x0_Hardware_0x1config.xml",
                "00_00_01upd.dat",
                "TPS_UpdaterTarget_00_00_01.img",
                "TPS_Target_Release_00_00_01.img"
                );

            _devices = new List<ProfinetDevice>
            {
                _profinetDevice_0x0584_0x0010
            };
        }

        public static ProfinetDevice[] GetAllDevices() => _devices.ToArray();
        public static void SetCurrentDevice(ProfinetDevice device) => CurrentDevice = device;
    }
}
