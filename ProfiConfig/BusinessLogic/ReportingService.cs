using ProfiConfig.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.BusinessLogic
{
    public class ReportingService
    {
        public ReportingService()
        {
            if(!Directory.Exists(Resources.ReportsDirectoryPath))
            {
                Directory.CreateDirectory(Resources.ReportsDirectoryPath);
            }
        }
    }
}
