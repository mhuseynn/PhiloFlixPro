using Philoflix.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;

namespace Philoflix.ViewModels
{
    public class IntroWindowViewModel
    {

        public ICommand close_command{ get; set; }


        public IntroWindowViewModel()
        {
            close_command = new RelayCommand(close!);
        }

        public void close(object pa)
        {
            NavigationWindow? window= pa as NavigationWindow;
            if (window != null)
            {
                window.Close();
            }
           
        }



    }
}
