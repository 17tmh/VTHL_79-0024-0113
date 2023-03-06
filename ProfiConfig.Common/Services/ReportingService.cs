using System.Diagnostics.CodeAnalysis;
using ProfiConfig.Common.Handlers;
using ProfiConfig.Common.Model;
using ProfiConfig.Common.Properties;

namespace ProfiConfig.Common.Services
{
    public class ReportingService
    {
        [AllowNull]
        public ModuleReport CurrentModuleReport { get; private set; }

        public ReportingService()
        {
            if (!Directory.Exists(Resources.ReportsDirectory))
                Directory.CreateDirectory(Resources.ReportsDirectory);
        }


        public void GenerateCurrentModuleReport()
        {
            var device = ProfinetHardwareHandler.CurrentHardware;
            var nowLocal = DateTimeOffset.Now;

            CurrentModuleReport = new ModuleReport(device.HardwareName,
                                                   device.HardwareVersion,
                                                   device.HardwareSapNumber,
                                                   CurrentSettingsHandler.CurrentSettings.Manufacturer,
                                                   device.Tps1ToolkitVersion,
                                                   nowLocal,
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeSerialNumber,
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeMacAddress,
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeMacAddress.GetIncremented(1),
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeMacAddress.GetIncremented(2)
                                                   );
        }


        public void WriteModuleReport()
        {
            var moduleReportFile = $"{CurrentModuleReport.TimestampInit:yyyy-MM-dd}" +
                                   $"_{CurrentModuleReport.HardwareSapNumber}" +
                                   $"_{CurrentModuleReport.SerialNumber}.json";
            var filePath = $"{Resources.ReportsDirectory}/{moduleReportFile}";
            File.WriteAllText(filePath, CurrentModuleReport.ToJson());
        }
    }
}
