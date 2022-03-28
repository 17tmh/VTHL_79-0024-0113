using System;
using System.Diagnostics;
using ProfiConfig.Events;
using ProfiConfig.Services;
using System.Linq;
using ProfiConfig.Utils;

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
                EventAggregator.Instance.Publish(new LogInfoEvent("\r\n### New module: Start. ###"));
                await _newModuleService.Run();
            }
            catch (Exception ex)
            {
                if (!IsExpectedException(ex))
                    throw;

                EventAggregator.Instance.Publish(new LogInfoEvent(GetExceptionMessage(ex)));
            }
            finally
            {
                IsEnabled = true;
                EventAggregator.Instance.Publish(new LogInfoEvent("### New module: Finished. ###"));
            }
            
        }

        private string GetExceptionMessage(Exception ex)
        {
            switch (ex)
            {
                case OperationCanceledException:
                    return ex.Message;
                case TimeoutException:
                    return ex.Message;
                case NoProgressDetectedException:
                    return ex.Message;
                case Tps1UnreachableException:
                    return ex.Message;
                default:
                    throw new UnreachableCodeException();
            }
        }

        private bool IsExpectedException(Exception ex)
        {
            return ex is OperationCanceledException ||
                   ex is TimeoutException ||
                   ex is NoProgressDetectedException ||
                   ex is Tps1UnreachableException;
        }

    }
}
