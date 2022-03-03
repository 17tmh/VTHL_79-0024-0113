using ProfiConfig.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
