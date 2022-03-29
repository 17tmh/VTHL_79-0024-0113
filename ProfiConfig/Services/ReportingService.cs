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

        public ReportingService()
        {
            if (!Directory.Exists(Resources.ReportsDirectoryPath))
            {
                Directory.CreateDirectory(Resources.ReportsDirectoryPath);
            }
        }

        public void SetCurrentOrderId(int orderId)
        {
            CurrentOrderId = orderId;
        }

        public bool MustCreateNewOrderReport()
        {
            var matchingOrderReports = GetMatchingOrderReports();
            switch (matchingOrderReports.Count())
            {
                case 0:
                    CreateNewOrderReport();
                    return true;
                case 1:
                    LoadExistingOrderReport(matchingOrderReports);
                    return false;
                default:
                    throw new Exception("Found more than one matching order report.");
            }
        }

        private void LoadExistingOrderReport(string[] matchingOrderReports)
        {
            try
            {
                CurrentOrderReportFilePath = matchingOrderReports[0];
                CurrentOrderReport = OrderReport.FromJson(File.ReadAllText(CurrentOrderReportFilePath));
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{CurrentOrderReportFilePath}\r\n" +
                                                $"Please check your setup!");
            }
            catch (JsonException)
            {
                throw new JsonException($"Invalid JSON in file:\r\n" +
                                        $"{CurrentOrderReportFilePath}\r\n" +
                                        $"Please check your setup!");
            }
        }

        private void CreateNewOrderReport()
        {
            var now = DateTimeOffset.Now;
            CurrentOrderReportFilePath = Resources.ReportsDirectoryPath + @"\" + $"{now.ToString("yyyy-MM-dd")}" +
                                         $"_OrderReport_{ProfiConfigSettings.CurrentSettings.Manufacturer.ToString().Replace(" ", "")}" +
                                         $"_{CurrentOrderId}.json";
            CurrentOrderReport = new OrderReport(now, now, ProfiConfigSettings.CurrentSettings.Manufacturer, CurrentOrderId);
            File.WriteAllText(CurrentOrderReportFilePath, CurrentOrderReport.ToJson());
        }

        private string[] GetMatchingOrderReports()
        {
            string orderRegex = @"20\d\d-[01]\d-[0123]\d_OrderReport_" +
               ProfiConfigSettings.CurrentSettings.Manufacturer.ToString().Replace(" ", "").Replace("(", @"\(").Replace(")", @"\)") +
               $"_{CurrentOrderId}.json";

            var allFiles = Directory.GetFiles(Resources.ReportsDirectoryPath);
            return allFiles.Where(filepath => Regex.IsMatch(Path.GetFileName(filepath), orderRegex)).ToArray();
        }



    }
}
