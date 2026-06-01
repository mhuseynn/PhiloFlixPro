
using Microsoft.Web.WebView2.Core;
using Philoflix.Models;
using Philoflix.ViewModels;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Philoflix.Views.Pages;


public partial class FilmPageView : Page
{
    public string _Id { get; set; }
    public FilmPageView(string Id)
    {
        _Id = Id;
        InitializeComponent();
 
        DataContext = new FilmPageViewModel(Id, webView1);
    }
}
