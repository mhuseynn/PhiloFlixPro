using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using Philoflix.Views.Windows;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace Philoflix.ViewModels;

public class LoginPageViewModel : NotificationService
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

    private string message;


    public string Message
    {
        get { return message; }
        set { message = value; OnPropertyChanged(); }
    }

    public ICommand forgotbtn { get; set; }

    public ICommand enter_command { get; set; }
    public ICommand createbtncommand { get; set; }


    public LoginPageViewModel()
    {
        var folder = new DirectoryInfo("../../../Database");
        var fullpath = Path.Combine(folder.FullName, "Users.json");

        if (File.Exists(fullpath))
        {
            var jsontxt = File.ReadAllText(fullpath);
            Users = JsonSerializer.Deserialize<List<User>>(jsontxt)!;
        }

        createbtncommand = new RelayCommand(go_signup!);
        forgotbtn = new RelayCommand(go_forgot!);

        enter_command = new RelayCommand(to_main!);
        User = new User();
        Message = "  ";
    }


    public void go_signup(object pa)
    {
        if (pa is Page page)
        {
            var SignUpPageView = new SignUpPageView();
            SignUpPageView.DataContext = new SignUpPageViewModel();
            page.NavigationService.Navigate(SignUpPageView);
        }
    }

    public void to_main(object pa)
    {
        bool ischeck = false;
        foreach (var item in Users)
        {
            if ((item.Username == User.Username) && item.Password == User.Password)
            {
                User = item;
                ischeck = true;
                break;
            }
        }
        if (ischeck)
        {
            Page? page = pa as Page;
            NavigationWindow window = new MainWindowView(User);
            User = new User();
            NavigationWindow intro_window = (NavigationWindow)NavigationWindow.GetWindow(page);
            intro_window.Close();
            window.ShowDialog();
        }
        else
        {
            Message = "Wrong Password or Username!!!";
        }
        

    }

    public void go_forgot(object pa)
    {
        if (pa is Page page)
        {
            var to_page = new EmailForPassPageView();
            to_page.DataContext = new EmailForUpdatePassViewModel();
            page.NavigationService.Navigate(to_page);
        }
    }
}
