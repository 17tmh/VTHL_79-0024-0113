using ProfiConfig.Events;
using ProfiConfig.Presenter;

namespace ProfiConfig.Commands
{
    public class InfoCommand : CommandBase
    {
        private readonly IInfoViewPresenter _infoViewPresenter;

        public InfoCommand(IInfoViewPresenter infoViewPresenter)
        {
            _infoViewPresenter = infoViewPresenter;

            EventAggregator.Instance.Subscribe<SerialPortOpened>(x => this.IsEnabled = false);
            EventAggregator.Instance.Subscribe<SerialPortClosed>(x => this.IsEnabled = true);
        }

        public override void Execute(object arg) => _infoViewPresenter.ShowInfoView();
    }
}
