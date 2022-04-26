using ProfiConfig.Common.Model;
using ProfiConfig.Model;

namespace ProfiConfig.Services
{
    public interface IReportingService
    {
        string CurrentOrderReportFilePath { get; }
        OrderReport CurrentOrderReport { get; }
        bool IsNewReport { get; }
        ModuleReport CurrentModuleReport { get; }

        public void SetCurrentOrderId(int orderId);
        public void LoadCurrentOrderReport();
        public void GenerateCurrentModuleReport();
        public void UpdateOrderReport();
        public void WriteModuleReport();
    }
}