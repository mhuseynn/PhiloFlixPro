using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using System.Windows.Controls;
using System.Windows.Input;

namespace Philoflix.ViewModels;

public class SignUpPageViewModel : NotificationService
{
    private User user;

    public User User
    {
        get { return user; }
        set { user = value; OnPropertyChanged(); }
    }
    //=======================================================================================================
    public ICommand back_command { get; set; }
    public ICommand signup_btn_command { get; set; }
    //=======================================================================================================
    public SignUpPageViewModel()
    {
        back_command = new RelayCommand(back_login!);
        signup_btn_command = new RelayCommand(verification!);
        User = new User();
    }
    //=======================================================================================================

    public void back_login(object pa)
    {
        if (pa is Page page)
        {
            var Loginpage = new LoginPageView();
            page.NavigationService.Navigate(Loginpage);
        }
    }

    public void verification(object pa) 
    {

        if (pa is Page page)
        {                
            var VerPage = new VerificationPageView();
            VerPage.DataContext = new VerificationPageViewModel(User);
            User = new User();
            page.NavigationService.Navigate(VerPage);
            
        }
    }
}
