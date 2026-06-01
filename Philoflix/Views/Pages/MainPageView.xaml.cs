using Philoflix.Models;
using Philoflix.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Philoflix.Views.Pages;


public partial class MainPageView : Page
{
    private User user;

    public User User
    {
        get { return user; }
        set { user = value;}
    }
  

    public Frame frame { get; set; }
    public MainPageView(User user,Frame frame)
    {
        this.frame = frame;
        User = user;
        DataContext = new MainPageViewModel(User, frame);
        InitializeComponent();
        
    }

  
    private void Button_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;            
        frame.NavigationService.Navigate(new FilmPageView(button.Content.ToString()!));
    }
    
}
