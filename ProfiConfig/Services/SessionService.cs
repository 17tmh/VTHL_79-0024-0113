using System;
using System.Windows.Forms;
using ProfiConfig.Model;
using ProfiConfig.View;

namespace ProfiConfig.Services
{
    public class SessionService : ISessionService
    {
        public enum Result
        {
            Valid,
            Invalid,
            Quit,
        }

        public int OrderId { get; private set; }
        public ProfinetDeviceInfo Device { get; private set; }

        public Result GetSessionInformation()
        {
            var sessionView = new SessionView();
            var result = sessionView.ShowDialog();

            if (result == DialogResult.OK)
            {
                if (TryGetResults(sessionView))
                    return Result.Valid;
                else
                    return Result.Invalid;
            }
            else
            {
                return Result.Quit;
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
