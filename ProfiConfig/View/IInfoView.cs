using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.View
{
    public interface IInfoView
    {
        public string Product { set; }
        public string Version { set; }
        public string HlelNumber { set; }
        public string SupportEmail { set; }
        public string Company { set; }
        public string Copyright { set; }

        public void Show();
    }
}
