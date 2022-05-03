using ProfiConfig.Common.Events;
using ProfiConfig.WinForms.Commands;
using ProfiConfig.WinForms.Services;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.Presenter
{
    public class ToolsViewPresenter
    {
        public ToolsViewPresenter(ToolsView toolsView, Dictionary<Type, IToolsCommand> commands, ICleanupService cleanupService)
        {
            toolsView.WireLights(cleanupService);

            toolsView.WireControlsWithCommands(commands);

            foreach (var command in commands)
            {
                command.Value.Init();
            }

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => toolsView.ResetSerialPortComboBoxText());
        }
    }
}
