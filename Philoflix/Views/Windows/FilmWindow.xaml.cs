using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace Philoflix.Views.Windows
{
    public partial class FilmWindow : Window
    {
        public FilmWindow(string movieId)
        {
            InitializeComponent();

            LoadFilm(movieId);
            GoFullScreen();
           
        }

        private async void LoadFilm(string movieId)
        {
            string filmUrl = $"https://multiembed.mov/?video_id={movieId}&tmdb=1";

            await webView.EnsureCoreWebView2Async();
            webView.Source = new Uri(filmUrl);
        }

        private void GoFullScreen()
        {
            WindowStyle = WindowStyle.None; // Removes window borders
            WindowState = WindowState.Normal; // Set to normal to get full control
            this.Topmost = true; // Keeps the window above others
            Left = 0; // Position to the left edge
            Top = 0; // Position to the top edge
            Width = SystemParameters.PrimaryScreenWidth; // Set width to screen width
            Height = SystemParameters.PrimaryScreenHeight; // Set height to screen height
        }
    }
}
