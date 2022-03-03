using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.BusinessLogic;

namespace ProfiConfig.Presenter
{
    public class MainViewPresenter
    {
        private readonly IMainView _mainView;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;

        public MainViewPresenter(IMainView mainView, IMessageBoxDisplayService messageBoxDisplayService)
        {
            _mainView = mainView;
            _messageBoxDisplayService = messageBoxDisplayService;


        }
    }
}
