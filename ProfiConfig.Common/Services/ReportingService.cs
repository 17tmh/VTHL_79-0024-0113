using ProfiConfig.Common.Handlers;
using ProfiConfig.Common.Model;
using ProfiConfig.Common.Properties;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ProfiConfig.Common.Services
{
    public class ReportingService
    {
        public int CurrentOrderId { get; private set; }
        [AllowNull]
        public string CurrentOrderReportFilePath { get; private set; }
        [AllowNull]
        public OrderReport CurrentOrderReport { get; private set; }
        public bool IsNewReport { get; private set; }
        [AllowNull]
        public ModuleReport CurrentModuleReport { get; private set; }

        public ReportingService()
        {
            if (!Directory.Exists(Resources.ReportsDirectory))
                Directory.CreateDirectory(Resources.ReportsDirectory);
        }

        public void SetCurrentOrderId(int orderId) => CurrentOrderId = orderId;

        public void LoadCurrentOrderReport()
        {
            var matchingOrderReports = GetMatchingOrderReports();
            switch (matchingOrderReports.Length)
            {
                case 0:
                    CreateNewOrderReport();
                    IsNewReport = true;
                    break;
                case 1:
                    LoadExistingOrderReport(matchingOrderReports[0]);
                    IsNewReport = false;
                    break;
                default:
                    throw new Exception("Found more than one matching order report.");
            }
        }

        public void GenerateCurrentModuleReport()
        {
            var device = ProfinetDeviceHandler.CurrentDevice;
            var nowLocal = DateTimeOffset.Now;

            CurrentModuleReport = new ModuleReport(device.HardwareName,
                                                   device.HardwareSapNumber,
                                                   CurrentSettingsHandler.CurrentSettings.Manufacturer,
                                                   CurrentOrderReport.OrderId,
                                                   device.Tps1ToolkitVersion,
                                                   device.ProfinetVendorId,
                                                   device.ProfinetDeviceId,
                                                   device.ProfinetGsdmlFile,
                                                   nowLocal,
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeSerialNumber,
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeMacAddress,
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeMacAddress.GetIncremented(1),
                                                   CurrentSettingsHandler.CurrentSettings.NextFreeMacAddress.GetIncremented(2)
                                                   );
        }

        private void LoadExistingOrderReport(string orderReportFilePath)
        {
            try
            {
                CurrentOrderReportFilePath = orderReportFilePath;
                CurrentOrderReport = OrderReport.FromJson(File.ReadAllText(CurrentOrderReportFilePath));
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{CurrentOrderReportFilePath}\r\n" +
                                                $"Please contact VTHL!");
            }
            catch (JsonException)
            {
                throw new JsonException($"Invalid JSON in file:\r\n" +
                                        $"{CurrentOrderReportFilePath}\r\n" +
                                        $"Please contact VTHL!");
            }
        }

        private void CreateNewOrderReport()
        {
            var nowLocal = DateTimeOffset.Now;
            var currentOrderReportFile = $"{nowLocal:yyyy-MM-dd}_OrderReport_{CurrentSettingsHandler.CurrentSettings.Manufacturer.ToStringNoSeperator()}_{CurrentOrderId}.json";
            CurrentOrderReportFilePath = $"{Resources.ReportsDirectory}/{currentOrderReportFile}";
            CurrentOrderReport = new OrderReport(nowLocal, nowLocal, CurrentSettingsHandler.CurrentSettings.Manufacturer, CurrentOrderId, new());
            File.WriteAllText(CurrentOrderReportFilePath, CurrentOrderReport.ToJson());
        }

        private string[] GetMatchingOrderReports()
        {
            // TODO: Make sure that timestamp in the filename (just the date) is plausible.
            var manufacturer = CurrentSettingsHandler.CurrentSettings.Manufacturer;
            string orderRegex = $@"20\d\d-[01]\d-[0123]\d_OrderReport_" +
                                $@"{manufacturer.FullName}\({manufacturer.VthlShortName}\)" +
                                $@"_{CurrentOrderId}.json";

            var allFiles = Directory.GetFiles(Resources.ReportsDirectory);

            return allFiles.Where(filepath => Regex.IsMatch(Path.GetFileName(filepath), orderRegex)).ToArray();
        }

        public void UpdateOrderReport()
        {
            CurrentOrderReport.Update(CurrentModuleReport);
            File.WriteAllText(CurrentOrderReportFilePath, CurrentOrderReport.ToJson());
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
