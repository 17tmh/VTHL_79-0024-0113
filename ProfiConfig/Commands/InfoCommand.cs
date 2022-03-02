using ProfiConfig.Events;
using ProfiConfig.View;

namespace ProfiConfig.Commands
{
    public class InfoCommand : CommandBase
    {
        private readonly IInfoView _infoView;

        public InfoCommand(IInfoView infoView)
        {
            _infoView = infoView;
        }

        public override void Execute(object _) => _infoView.Show();
    }
}
