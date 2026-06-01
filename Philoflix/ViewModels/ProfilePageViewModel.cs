using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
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
    public class ProfilePageViewModel : NotificationService
    {
        private User user;

        public User User
        {
            get { return user; }
            set { user = value; OnPropertyChanged(); }
        }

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

        public ICommand save_command { get; set; }
        public ICommand back_command { get; set; }
        public ProfilePageViewModel(User user)
        {
            var folder = new DirectoryInfo("../../../Database");
            var fullpath = Path.Combine(folder.FullName, "Users.json");

            if (File.Exists(fullpath))
            {
                var jsontxt = File.ReadAllText(fullpath);
                Users = JsonSerializer.Deserialize<List<User>>(jsontxt);
            }
          

            User = user;
            back_command = new RelayCommand(to_main);
            save_command = new RelayCommand(save_changes);
        }

        public void to_main(object pa)
        {
            if (pa is Page page)
            {
                page.NavigationService.GoBack();
            }
        }

        public void save_changes(object pa)
        {
            foreach (var item in Users)
            {
                if (item.Email == User.Email)
                {
                    item.Username = User.Username;
                    item.Password = User.Password;
                    break;
                }
            }

            var users = JsonSerializer.Serialize<List<User>>(Users);

            File.WriteAllText("../../../Database/Users.json", users);

        }





    }
}
