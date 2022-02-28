using ProfiConfig.Events;
using ProfiConfig.View;

namespace ProfiConfig.Commands
{
    public class ShowInfoViewCommand : CommandBase
    {
        private readonly IInfoView _infoView;

        public ShowInfoViewCommand(IInfoView infoView)
        {
            _infoView = infoView;
            EventAggregator.Instance.Subscribe<NewStatusMessage>(x => this.IsEnabled = !this.IsEnabled);
        }

        public override void Execute() => _infoView.Show();
    }
}
