using ProfiConfig.Model;
using ProfiConfig.Properties;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;
using System.Text.Json;

namespace ProfiConfig.Services
{
    public class ReportingService : IReportingService
    {
        public int CurrentOrderId { get; private set; }
        public string CurrentOrderReportFilePath { get; private set; }
        public OrderReport CurrentOrderReport { get; private set; }
        public bool IsNewReport { get; private set; }
        public ModuleReport CurrentModuleReport { get; private set; }

        public ReportingService()
        {
            if (!Directory.Exists(Resources.ReportsDirectoryPath))
                Directory.CreateDirectory(Resources.ReportsDirectoryPath);
        }

        public void SetCurrentOrderId(int orderId) => CurrentOrderId = orderId;

        public void LoadCurrentOrderReport()
        {
            var matchingOrderReports = GetMatchingOrderReports();
            switch (matchingOrderReports.Count())
            {
                case 0:
                    CreateNewOrderReport();
                    IsNewReport =  true;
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
            var device = ProfinetDeviceInfo.CurrentDevice;
            var settings = ProfiConfigSettings.CurrentSettings;
            var nowLocal = DateTimeOffset.Now;

            if (settings.SerialLeft == 0)
            {
                throw new InvalidOperationException("There are no more free MacAddresses and SerialNumbers left!\r\n" +
                                                    "Please contact VTHL to get new ones.");
            }

            CurrentModuleReport = new ModuleReport(device.HardwareName,
                                                   device.HardwareSapNumber,
                                                   settings.Manufacturer,
                                                   CurrentOrderReport.OrderId,
                                                   device.Tps1ToolkitVersion,
                                                   device.ProfinetVendorId,
                                                   device.ProfinetDeviceId,
                                                   device.ProfinetGsdmlFile,
                                                   nowLocal,
                                                   settings.NextFreeSerialNumber,
                                                   settings.NextFreeMacAddress,
                                                   settings.NextFreeMacAddress.GetIncremented(1),
                                                   settings.NextFreeMacAddress.GetIncremented(2)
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
            var manufacturer = ProfiConfigSettings.CurrentSettings.Manufacturer;
            CurrentOrderReportFilePath = Resources.ReportsDirectoryPath + @"\" + $"{nowLocal.ToString("yyyy-MM-dd")}" +
                                         $"_OrderReport_{manufacturer.FullName}({manufacturer.VthlShortName})" +
                                         $"_{CurrentOrderId}.json";
            CurrentOrderReport = new OrderReport(nowLocal, nowLocal, ProfiConfigSettings.CurrentSettings.Manufacturer, CurrentOrderId);
            File.WriteAllText(CurrentOrderReportFilePath, CurrentOrderReport.ToJson());
        }

        private string[] GetMatchingOrderReports()
        {
            // TODO: Check if timestamp in the filename (just the date) is plausible.
            var manufacturer = ProfiConfigSettings.CurrentSettings.Manufacturer;
            string orderRegex = $@"20\d\d-[01]\d-[0123]\d_OrderReport_" +
                                $@"{manufacturer.FullName}\({manufacturer.VthlShortName}\)" +
                                $@"_{CurrentOrderId}.json";

            var allFiles = Directory.GetFiles(Resources.ReportsDirectoryPath);
            return allFiles.Where(filepath => Regex.IsMatch(Path.GetFileName(filepath), orderRegex)).ToArray();
        }

        public void UpdateOrderReport()
        {
            CurrentOrderReport.UpdateTimestampLastModified(CurrentModuleReport);
            CurrentOrderReport.AddModuleReport(CurrentModuleReport);

            File.WriteAllText(CurrentOrderReportFilePath, CurrentOrderReport.ToJson());
        }

        public void WriteModuleReport()
        {
            var filePath = Resources.ReportsDirectoryPath + @"\" +
                           $"{CurrentModuleReport.TimestampInit.ToString("yyyy-MM-dd")}" +
                           $"_{CurrentModuleReport.HardwareSapNumber}" +
                           $"_{CurrentModuleReport.SerialNumber}.json";
            File.WriteAllText(filePath, CurrentModuleReport.ToJson());
        }
    }
}
