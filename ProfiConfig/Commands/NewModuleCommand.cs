using ProfiConfig.Common.Exceptions;
using ProfiConfig.Events;
using ProfiConfig.Services;
using System;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class NewModuleCommand : CommandBase
    {
        private readonly INewModuleService _newModuleService;

        public NewModuleCommand(INewModuleService newModuleService)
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
                EventAggregator.Instance.Publish(new LogInfoEvent("\r\n### New module: Start. ###"));
                await _newModuleService.Run();
                IsEnabled = true;
            }
            catch (OperationCanceledException ex)
            {
                EventAggregator.Instance.Publish(new LogInfoEvent(ex.Message));
                IsEnabled = true;
            }
            catch (Exception ex) when (ex is InvalidOperationException ||
                                       ex is TimeoutException ||
                                       ex is NoProgressDetectedException ||
                                       ex is UnreachableCodeException)
            {
                EventAggregator.Instance.Publish(new LogErrorEvent(ex.Message));
            }
            finally
            {
                EventAggregator.Instance.Publish(new LogInfoEvent("### New module: Finished. ###"));
            }

        }
    }
}
