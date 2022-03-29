namespace ProfiConfig.Services
{
    public interface IReportingService
    {
        public void SetCurrentOrderId(int orderId);
        public bool MustCreateNewOrderReport();
    }
}