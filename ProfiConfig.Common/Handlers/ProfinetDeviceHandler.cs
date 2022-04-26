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
            _profinetDevice_0x0584_0x0010 = new ProfinetDevice(
                "HS4-PROFINET",
                "250.01932710",
                "D1.5.0.7",
                new ProfinetId(0x0584),
                new ProfinetId(0x0010),
                "GSDML-V2.32-Voith_VTHL_0x0584-HS4_Profinet_0x0010-20201010.xml",
                "0x0584_0x0010_config.xml",
                "584_10_01upd.dat",
                "TPS_UpdaterTarget.img",
                "TPS_Target_Debug_D1507.img"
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
