using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Philoflix.ViewModels
{
    public class MainWindowViewModel : NotificationService
    {
        private User user;

        public User User
        {
            get { return user; }
            set { user = value; OnPropertyChanged(); }



        }

        public Frame main_frame { get; set; }
        public MainWindowViewModel(User user,Frame frame) 
        {
            main_frame= frame;
            frame.Content = new MainPageView(user, main_frame);

        }
    }
}
