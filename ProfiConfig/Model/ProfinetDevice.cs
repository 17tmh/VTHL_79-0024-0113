using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Model
{
    public class ProfinetDevice : IProfinetDevice
    {
        public static readonly IProfinetDevice ProfinetDevice_0x0584_0x0010;

        public string HardwareName { get; private set; }
        public string HardwareSapNumber { get; private set; }
        public string Tps1ToolkitVersion { get; private set; }
        public ProfinetVendorIdDeviceId ProfinetVendorId { get; private set; }
        public ProfinetVendorIdDeviceId ProfinetDeviceId { get; private set; }
        public string ProfinetGsdmlFile { get; private set; }
        public string ConfigXmlFile { get; private set; }
        public string Tps1UpdaterControlFile { get; private set; }
        public string UpdaterImageFile { get; private set; }
        public string TargetImageFile { get; private set; }

        static ProfinetDevice()
        {
            ProfinetDevice_0x0584_0x0010 = new ProfinetDevice(
                "HS4-PROFINET",
                "250.01932710",
                "D1.5.0.7",
                new ProfinetVendorIdDeviceId(0x0584),
                new ProfinetVendorIdDeviceId(0x0010),
                "GSDML-V2.32-Voith_VTHL_0x0584-HS4_Profinet_0x0010-20201010.xml",
                "0x0584_0x0010_config.xml",
                "584_10_01upd.dat",
                "TPS_UpdaterTarget.img",
                "TPS_Target_Debug_D1507.img"
                );
        }

        public ProfinetDevice(string hardwareName,
                              string hardwareSapNumber,
                              string tps1ToolkitVersion,
                              ProfinetVendorIdDeviceId profinetVendorId,
                              ProfinetVendorIdDeviceId profinetDeviceId,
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
    }
}
