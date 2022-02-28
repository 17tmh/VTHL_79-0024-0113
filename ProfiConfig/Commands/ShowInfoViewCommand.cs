using ProfiConfig.Events;
using ProfiConfig.Presenter;

namespace ProfiConfig.Commands
{
    public class ShowInfoViewCommand : CommandBase
    {
        private readonly IInfoViewPresenter _infoViewPresenter;

        public ShowInfoViewCommand(IInfoViewPresenter infoViewPresenter)
        {
            _infoViewPresenter = infoViewPresenter;

            EventAggregator.Instance.Subscribe<SerialPortOpened>(x => this.IsEnabled = false);
            EventAggregator.Instance.Subscribe<SerialPortClosed>(x => this.IsEnabled = true);
        }

        public override void Execute() => _infoViewPresenter.ShowInfoView();
    }
}
