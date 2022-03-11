using System;
using System.IO;
using ProfiConfig.Properties;

namespace ProfiConfig.Services
{
    public class ReportingService : IReportingService
    {
        public int CurrentOrderId { get; private set; }

        public ReportingService()
        {
            if (!Directory.Exists(Resources.ReportsDirectoryPath))
            {
                Directory.CreateDirectory(Resources.ReportsDirectoryPath);
            }
        }

        public void SetOrderId(int orderId)
        {
            CurrentOrderId = orderId;
        }


    }
}
