using ProfiConfig.Commands;
using ProfiConfig.Services;
using System;
using System.Collections.Generic;

namespace ProfiConfig.View
{
    public interface IToolsView
    {
        public void WireControlsWithCommands(Dictionary<Type, IToolsCommand> commands);
        void WireLights(ICleanupService cleanupService);
    }
}