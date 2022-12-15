using ProfiConfig.Common.Model;
using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.UiServices
{
    public class SessionService : ISessionService
    {
        public int OrderId { get; private set; }
        public ProfinetHardware Device { get; private set; }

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
            if (sessionView.Device is ProfinetHardware device)
            {
                Device = device;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
