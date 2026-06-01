using Philoflix.Commands;
using Philoflix.Views.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace Philoflix.ViewModels
{
    public class WelcomePageViewModel
    {
        public ICommand go_login { get; set; }

        public WelcomePageViewModel()
        {
            go_login = new RelayCommand(goLogin!);
        }


        public void goLogin(object pa)
        {
            if (pa is Page page)
            {
                var loginPage =  new LoginPageView();
                page.NavigationService.Navigate(loginPage);
            }
        }
    }
}
