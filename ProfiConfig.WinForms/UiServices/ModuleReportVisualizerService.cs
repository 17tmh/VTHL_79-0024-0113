using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.UiServices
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
