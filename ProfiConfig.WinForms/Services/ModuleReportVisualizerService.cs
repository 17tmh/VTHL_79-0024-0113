using ProfiConfig.Common;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.Services
{
    public class ModuleReportVisualizerService : IModuleReportVisualizer
    {

        public bool ShowModuleReport(string report)
        {
            var moduleReportDialog = new ModuleReportView();
            moduleReportDialog.ShowModuleReport(report);
            
            if (moduleReportDialog.ShowDialog() == DialogResult.OK)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
