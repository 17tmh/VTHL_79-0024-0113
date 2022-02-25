using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.View
{
    public interface IInfoView
    {
        public string Product { get; set; }
        public string Version { get; set; }
        public string HlelNumber { get; set; }
        public string SupportEmail { get; set; }
        public string Company { get; set; }
        public string Copyright { get; set; }

        public void Show();
    }
}
