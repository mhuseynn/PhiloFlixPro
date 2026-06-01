using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace Philoflix.ViewModels;

public class MainPageViewModel : NotificationService
{

    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; OnPropertyChanged(); }
    }
    //
    //
    // 

    public string film_id { get; set; }

    private readonly Frame frame;

    //
    //
    // User

    private User user;

    public User User
    {
        get { return user; }
        set { user = value; OnPropertyChanged(); }
    }
    //
    //
    // 

    //=======================================================================================================================

    //
    //   ObservableCollection For Top Rated Movies
    // 

    private ObservableCollection<Movie> topRatedMovies;

    public ObservableCollection<Movie> TopRatedMovies
    {
        get { return topRatedMovies; }
        set { topRatedMovies = value; OnPropertyChanged(); }
    }
    //
    //   
    // 


    //
    //   ObservableCollection For Top Rated Movies
    // 

    private ObservableCollection<Movie> toptrendingmovies;

    public ObservableCollection<Movie> TopTrendingMovies
    {
        get { return toptrendingmovies; }
        set { toptrendingmovies = value; OnPropertyChanged(); }
    }
    //
    //   
    // 

    //=======================================================================================================================

    //
    //   ObservableCollection For Search results
    // 

    private ObservableCollection<Movie> searchResults;

    public ObservableCollection<Movie> SearchResults
    {
        get { return searchResults; }
        set { searchResults = value; OnPropertyChanged(); }
    }
    //
    //   
    // 

    //=======================================================================================================================

    //
    //   ObservableCollection For Display data
    // 
    private ObservableCollection<Movie> for_display_data;

    public ObservableCollection<Movie> For_display_data
    {
        get { return for_display_data; }
        set { for_display_data = value; OnPropertyChanged(); }
    }
    //
    //   
    // 

    //=======================================================================================================================

    //
    //   Property For search textbox searching
    // 

    private string searchQuery;

    public string SearchQuery
    {
        get { return searchQuery; }
        set { searchQuery = value; OnPropertyChanged(); }
    }
    //
    //   
    // 
    //=======================================================================================================================
    //
    //   Command For Search Button
    // 
    public ICommand search_command { get; set; }
    //
    //   
    // 

    //
    // Go To User Profile
    //
    public ICommand go_profile { get; set; }
    //
    //
    //

    //
    // Go To User Profile
    //
    public ICommand go_film { get; set; }
    //
    //
    //

    //=======================================================================================================================

    //
    //   Constructor
    // 
    public MainPageViewModel(User user, Frame frame)
    {
        User = user;
        this.frame = frame;



        FetchTopRatedMovies();
        FetchTopTrendingMovies();

        search_command = new RelayCommand(ExecuteSearch!);

        go_profile = new RelayCommand(to_profile!);

        //go_film = new RelayCommand(to_film_page);

        Name = $"Hi,{user.Username}";
    }
    //
    //   
    // 

    //=======================================================================================================================

    //Get Search  movies
    public async void SearchMovies(string query)
    {
        try
        {
            List<Movie> searchResultsList = await GetSearchResults(query);
            if (searchResultsList != null)
            {
                
                SearchResults = new ObservableCollection<Movie>(searchResultsList);            
            }
            else
            {
                Console.WriteLine("Error: SearchResultsList is null");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error searching movies: {ex.Message}");
        }
    }

    private async Task<List<Movie>> GetSearchResults(string query)
    {
        var apiKey = "67c3d1a7f8c710efccd01f2b3ec498a8";
        var apiUrl = $"https://api.themoviedb.org/3/search/movie?api_key={apiKey}&query={query}";

        using (var httpClient = new HttpClient())
        {
            try
            {
                // Send GET request to the API
                HttpResponseMessage response = await httpClient.GetAsync(apiUrl);

                // Check if the request was successful (status code 200)
                response.EnsureSuccessStatusCode();

                // Read the content as a string
                string content = await response.Content.ReadAsStringAsync();

                // Deserialize the JSON response into a C# object
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                SearchMoviesResponse searchMoviesResponse = JsonSerializer.Deserialize<SearchMoviesResponse>(content, options);

                // Access the list of movies from the response
                List<Movie> searchResults = searchMoviesResponse?.Results ?? new List<Movie>();

                return searchResults;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        return new List<Movie>();
    }

    //=======================================================================================================================



    //Get top rated movies

    private async void FetchTopRatedMovies()
    {
        try
        {
            List<Movie> topRatedMoviesList = await GetTopRatedMovies();
            if (topRatedMoviesList != null)
            {
                //For_display_data = new ObservableCollection<Movie>(topRatedMoviesList);
                TopRatedMovies = new ObservableCollection<Movie>(topRatedMoviesList);

            }
            else
            {
                Console.WriteLine("Error: TopRatedMoviesList is null");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching top-rated movies: {ex.Message}");
        }
    }

    
    private async Task<List<Movie>> GetTopRatedMovies()
    {
        var apiKey = "67c3d1a7f8c710efccd01f2b3ec498a8";
        var apiUrl = $"https://api.themoviedb.org/3/movie/top_rated?api_key={apiKey}";

        using (var httpClient = new HttpClient())
        {
            try
            {
                
                HttpResponseMessage response = await httpClient.GetAsync(apiUrl);

                
                response.EnsureSuccessStatusCode();

                
                string content = await response.Content.ReadAsStringAsync();

                
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                TopRatedMoviesResponse topRatedMoviesResponse = JsonSerializer.Deserialize<TopRatedMoviesResponse>(content, options);

                
                List<Movie> topRatedMovies = topRatedMoviesResponse?.Results ?? new List<Movie>();

                return topRatedMovies;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        return new List<Movie>();
    }
    //end
    //=======================================================================================================================


    //=======================================================================================================================



    //Get top trending movies

    private async void FetchTopTrendingMovies()
    {
        try
        {
            List<Movie> topTrendingMoviesList = await GetTopTrendingMovies();
            if (topTrendingMoviesList != null)
            {
                
                TopTrendingMovies = new ObservableCollection<Movie>(topTrendingMoviesList);

            }
            else
            {
                Console.WriteLine("Error: TopRatedMoviesList is null");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching top-rated movies: {ex.Message}");
        }
    }


    private async Task<List<Movie>> GetTopTrendingMovies()
    {
        var apiKey = "67c3d1a7f8c710efccd01f2b3ec498a8";
        var apiUrl = $"https://api.themoviedb.org/3/trending/movie/week?api_key={apiKey}";

        using (var httpClient = new HttpClient())
        {
            try
            {

                HttpResponseMessage response = await httpClient.GetAsync(apiUrl);


                response.EnsureSuccessStatusCode();


                string content = await response.Content.ReadAsStringAsync();


                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                TopRatedMoviesResponse topRatedMoviesResponse = JsonSerializer.Deserialize<TopRatedMoviesResponse>(content, options);


                List<Movie> topRatedMovies = topRatedMoviesResponse?.Results ?? new List<Movie>();

                return topRatedMovies;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        return new List<Movie>();
    }
    //end
    //=======================================================================================================================

    public void ExecuteSearch(object pa)
    {
        SearchMovies(SearchQuery);
    }



    public void to_profile(object pa)
    {
        if (pa is Page page)
        {
            var profile_page = new ProfilePageView();
            profile_page.DataContext = new ProfilePageViewModel(User);
            page.NavigationService.Navigate(profile_page);
        }
    }

    //public void to_film_page(object pa)
    //{
    //    var film_page = new FilmPageView("id");
    //    film_page.DataContext = new FilmPageViewModel("id");
    //    frame.NavigationService.Navigate(film_page);
    //}



}




