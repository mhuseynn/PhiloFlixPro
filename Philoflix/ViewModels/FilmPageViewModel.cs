
using Philoflix.Commands;
using Philoflix.Models;
using System;
using System.Net.Http;
using System.Security.Policy;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows;
using System.Linq;
using Philoflix.Views.Windows; // For LINQ extension methods like OfType
using Philoflix.Services;
using System.ComponentModel;
using CefSharp;
using CefSharp.Wpf;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.WinForms;
using CefSharp.DevTools.Page;


namespace Philoflix.ViewModels
{
    public class FilmPageViewModel:NotificationService
    {

        private readonly string apiKey = "67c3d1a7f8c710efccd01f2b3ec498a8";
        private readonly string apiUrl = "https://api.themoviedb.org/3/movie/";
        

        public ICommand back_command { get; set; }
        public ICommand FullScreenCommand { get; set; }
        public string Url { get; set; }
        public Movie Film { get; set; }
        public Video? Video { get; set; }
        public Url uri { get; set; }

        public string Id { get; set; }


        private Uri weburl;

        public Uri WebUrl
        {
            get { return weburl; }
            set { weburl = value;OnPropertyChanged(); }
        }

        public Microsoft.Web.WebView2.Wpf.WebView2 webViewControl { get;  set; }

        public FilmPageViewModel(string movieId, Microsoft.Web.WebView2.Wpf.WebView2 webControl)
        {
            
            Id = movieId;
            back_command = new RelayCommand(main_page);
            FullScreenCommand = new RelayCommand(OpenFilm);
            
            webViewControl= webControl;

            Task.Run(async () => await LoadFilmDetails(movieId)).Wait();

            InitializeAsync(movieId, webControl);

        }

        private void OpenFilm(object pa)
        {
            var filmWindow = new FilmWindow(Id);
            filmWindow.Show();
        }
        private async void InitializeAsync(string movieId, Microsoft.Web.WebView2.Wpf.WebView2 webControl)
        {
            await LoadFilmDetails(movieId);

            Url = $"https://multiembed.mov/?video_id={movieId}&tmdb=1";

            await webControl.EnsureCoreWebView2Async();

            webControl.Source = new Uri(Url, UriKind.Absolute);

            webControl.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested!;
        }
        
        private void CoreWebView2_NewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            // Cancel the new window request to block pop-ups
            e.Handled = true;
        }
        
       

     



        private async Task LoadFilmDetails(string movieId)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetAsync($"{apiUrl}{movieId}?api_key={apiKey}");
                    response.EnsureSuccessStatusCode();

                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    Film = JsonSerializer.Deserialize<Movie>(content, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading film details: {ex.Message}");
            }
        }

        public void main_page(object pa)
        {
            if (pa is Page page)
            {
                page.NavigationService.GoBack();
            }
        }
    }
}


