using System;
using System.Windows.Forms;
using ProfiConfig.Model;
using ProfiConfig.View;

namespace ProfiConfig.Services
{
    public enum SessionDialogResult
    {
        Valid,
        Invalid,
        Quit,
    }

    public class SessionService : ISessionService
    {
        public int OrderId { get; private set; }
        public ProfinetDeviceInfo Device { get; private set; }

        public SessionDialogResult GetSessionInformation()
        {
            var sessionView = new SessionView();
            var result = sessionView.ShowDialog();

            if (result == DialogResult.OK)
            {
                if (TryGetResults(sessionView))
                    return SessionDialogResult.Valid;
                else
                    return SessionDialogResult.Invalid;
            }
            else
            {
                return SessionDialogResult.Quit;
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
