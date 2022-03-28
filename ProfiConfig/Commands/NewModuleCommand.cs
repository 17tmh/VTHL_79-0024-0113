using System;
using System.Diagnostics;
using ProfiConfig.Events;
using ProfiConfig.Services;

namespace ProfiConfig.Commands
{
    public class NewModuleCommand : CommandBase
    {
        NewModuleService _newModuleService;

        public NewModuleCommand(NewModuleService newModuleService)
        {
            _newModuleService = newModuleService;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => IsEnabled = false);
        }

        public override async void Execute(object modeObject)
        {
            Debug.Assert(IsEnabled);

            try
            {
                IsEnabled = false;
                EventAggregator.Instance.Publish(new LogInfoEvent("New module: Start."));
                await _newModuleService.Start();
                EventAggregator.Instance.Publish(new LogInfoEvent("New module: Finished."));
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                IsEnabled = true;
            }
            
        }

    }
}
