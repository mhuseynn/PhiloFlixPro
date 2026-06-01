using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Input;

namespace Philoflix.ViewModels;

public class ChangePassPageViewModel : NotificationService
{
    private string entered_password;

    public string Entered_password
    {
        get { return entered_password; }
        set { entered_password = value; OnPropertyChanged(); }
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

    private User user1;

    public User User1
    {
        get { return user1; }
        set { user1 = value; OnPropertyChanged(); }
    }
   

    public ICommand pass_btn { get; set; }
    public ChangePassPageViewModel(List<User> users, User user)
    {
        Users = users;
        User1 = user;
        
        pass_btn = new RelayCommand(update_pass!);
    }

    public void update_pass(object pa)
    {
        foreach (var item in Users)
        {
            if (item.Email == User1.Email)
            {
                item.Password = Entered_password;
                break;
            }
        }

        var users = JsonSerializer.Serialize<List<User>>(Users);

        File.WriteAllText("../../../Database/Users.json", users);

        if (pa is Page page)
        {
            var go_page = new WelcomePageView();
            page.NavigationService.Navigate(go_page);
        }
    }


}
