using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Presenter
{
    public class MainViewPresenter
    {
        private readonly IMainView _mainView;

        public MainViewPresenter(IMainView mainView)
        {
            _mainView = mainView;

            new SessionView().ShowDialog();
        }
    }
}
