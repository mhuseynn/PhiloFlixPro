using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace Philoflix.ViewModels
{
    public class EmailForUpdatePassViewModel : NotificationService
    {
        private List<User> users;

        public List<User> Users
        {
            get => users;
            set
            {
                users = value;
                OnPropertyChanged();
            }
        }


        private string user_entered_email;

        public string User_entered_email
        {
            get { return user_entered_email; }
            set { user_entered_email = value; OnPropertyChanged(); }
        }


        public User user { get; set; }
        public ICommand sendbtn { get; set; }

        public EmailForUpdatePassViewModel()
        {
            var folder = new DirectoryInfo("../../../Database");
            var fullpath = Path.Combine(folder.FullName, "Users.json");
            FileInfo fileInfo = new FileInfo(fullpath);
            if (File.Exists(fullpath) && fileInfo.Length != 0)
            {
                var jsontxt = File.ReadAllText(fullpath);
                Users = JsonSerializer.Deserialize<List<User>>(jsontxt);
            }


            sendbtn = new RelayCommand(Send!, CanSend!);
        }

        public bool CanSend(object pa)
        {
            foreach (var item in users)
            {
                if (item.Email == User_entered_email)
                {
                    user = item;
                    return true;
                }

            }
            return false;
        }

        public void Send(object pa)
        {
            if (pa is Page page)
            {
                var to_page = new VerificationPageView();
                to_page.DataContext = new VerificationPageViewModel(user, true);
                page.NavigationService.Navigate(to_page);
            }
        }


    }
}
