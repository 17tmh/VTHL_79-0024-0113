using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Model
{
    public class ProfinetDeviceInfo
    {
        private static readonly ProfinetDeviceInfo _profinetDevice_0x0584_0x0010;
        private static readonly List<ProfinetDeviceInfo> _devices;

        public static ProfinetDeviceInfo CurrentDevice { get; private set; }

        public string HardwareName { get; private set; }
        public string HardwareSapNumber { get; private set; }
        public string Tps1ToolkitVersion { get; private set; }
        public ProfinetId ProfinetVendorId { get; private set; }
        public ProfinetId ProfinetDeviceId { get; private set; }
        public string ProfinetGsdmlFile { get; private set; }
        public string ConfigXmlFile { get; private set; }
        public string Tps1UpdaterControlFile { get; private set; }
        public string UpdaterImageFile { get; private set; }
        public string TargetImageFile { get; private set; }

        static ProfinetDeviceInfo()
        {
            _profinetDevice_0x0584_0x0010 = new ProfinetDeviceInfo(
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

            _devices = new List<ProfinetDeviceInfo>
            {
                _profinetDevice_0x0584_0x0010
            };
        }

        public static ProfinetDeviceInfo[] GetAllDevices()
        {
            return _devices.ToArray();
        }

        public static void SetCurrentDevice(ProfinetDeviceInfo device)
        {
            CurrentDevice = device;
        }

        public ProfinetDeviceInfo(string hardwareName,
                              string hardwareSapNumber,
                              string tps1ToolkitVersion,
                              ProfinetId profinetVendorId,
                              ProfinetId profinetDeviceId,
                              string profinetGsdmlFile,
                              string configXmlFil,
                              string tps1UpdaterControlFile,
                              string updaterImageFile,
                              string targetImageFile)
        {
            HardwareName = hardwareName;
            HardwareSapNumber = hardwareSapNumber;
            Tps1ToolkitVersion = tps1ToolkitVersion;
            ProfinetVendorId = profinetVendorId;
            ProfinetDeviceId = profinetDeviceId;
            ProfinetGsdmlFile = profinetGsdmlFile;
            ConfigXmlFile = configXmlFil;
            Tps1UpdaterControlFile = tps1UpdaterControlFile;
            UpdaterImageFile = updaterImageFile;
            TargetImageFile = targetImageFile;
        }

        public override string ToString()
        {
            return $"Profinet VendorId={ProfinetVendorId} DeviceId={ProfinetVendorId}";
        }
    }
}
