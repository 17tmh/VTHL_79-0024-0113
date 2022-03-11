using ProfiConfig.Events;
using ProfiConfig.Provider;
using System.Diagnostics;
using ProfiConfig.Services;
using ProfiConfig.Utils;
using System.Threading.Tasks;
using System;

namespace ProfiConfig.Commands
{
    public class CloseSerialPortCommand : CommandBase
    {
        private readonly ISerialProvider _serialProvider;
        private readonly NewModuleService _newModuleService;

        public CloseSerialPortCommand(ISerialProvider serialProvider, NewModuleService newModuleService)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;

            //EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            //EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            try
            {
                bool result = await _newModuleService.TryCancel();
                if (result)
                {
                    EventAggregator.Instance.Publish(new LogInfoEvent($"Canceled! {MiscUtils.GetThreadId()}"));
                }
                else
                {
                    EventAggregator.Instance.Publish(new LogInfoEvent($"NOT Canceled! {MiscUtils.GetThreadId()}"));
                }

                if (_serialProvider.TryClose())
                {
                    EventAggregator.Instance.Publish(new SerialClosedEvent());
                }

                //if (await Task.Run(() => _serialProvider.TryClose()))
                //{
                //    EventAggregator.Instance.Publish(new SerialClosedEvent());
                //}
            }
            catch (Exception)
            {
                throw;
            }
            

        }
    }
}
