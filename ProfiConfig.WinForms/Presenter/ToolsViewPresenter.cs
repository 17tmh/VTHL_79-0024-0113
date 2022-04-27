using ProfiConfig.Commands;
using ProfiConfig.Common.Events;
using ProfiConfig.Services;
using ProfiConfig.View;
using System;
using System.Collections.Generic;

namespace ProfiConfig.Presenter
{
    public class ToolsViewPresenter
    {
        public ToolsViewPresenter(IToolsView toolsView, Dictionary<Type, IToolsCommand> commands, ICleanupService cleanupService)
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
