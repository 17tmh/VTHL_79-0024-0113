using ProfiConfig.Model;
using ProfiConfig.View;
using System;

namespace ProfiConfig.Services
{
    public class SessionService : ISessionService
    {
        public int OrderId { get; private set; }
        public ProfinetDeviceInfo Device { get; private set; }

        public bool GetSessionInformation()
        {
            var sessionView = new SessionView();
            var result = sessionView.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                return TryGetResults(sessionView);
            }
            else
            {
                return false;
            }
        }

        private bool TryGetResults(SessionView sessionView)
        {
            return TryGetOrderId(sessionView) && TryGetDevice(sessionView);
        }

        private bool TryGetOrderId(SessionView sessionView)
        {
            if (int.TryParse(sessionView.OrderId, out int parseResult))
            {
                OrderId = parseResult;
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool TryGetDevice(SessionView sessionView)
        {
            if(sessionView.Device is ProfinetDeviceInfo)
            {
                Device = (ProfinetDeviceInfo)sessionView.Device;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
