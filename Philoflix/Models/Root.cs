using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Philoflix.Models
{
    public class Movie
    {
        public bool Adult { get; set; }
        public string BackdropPath { get; set; }
        public BelongsToCollection BelongsToCollection { get; set; }
        public int Budget { get; set; }
        public List<Genre> Genres { get; set; }
        public string Homepage { get; set; }
        public int Id { get; set; }
        public string ImdbId { get; set; }
        public string OriginalLanguage { get; set; }
        public string OriginalTitle { get; set; }
        public string Overview { get; set; }
        public double Popularity { get; set; }
        public string poster_path { get; set; }
        public List<ProductionCompany> ProductionCompanies { get; set; }
        public List<ProductionCountry> ProductionCountries { get; set; }
        public string ReleaseDate { get; set; }
        public int Revenue { get; set; }
        public int Runtime { get; set; }
        public List<SpokenLanguage> SpokenLanguages { get; set; }
        public string Status { get; set; }
        public string Tagline { get; set; }
        public string Title { get; set; }
        public bool Video { get; set; }
        public double VoteAverage { get; set; }
        public int VoteCount { get; set; }
        public string FullPosterPath
        {
            get
            {
                try
                {
                    return $"https://image.tmdb.org/t/p/w500{poster_path}";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error constructing FullPosterPath: {ex.Message}");
                    return string.Empty;
                }
            }
        }


        public string YoutubeVideo
        {
            get
            {
                try
                {
                    return $"";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error constructing FullPosterPath: {ex.Message}");
                    return string.Empty;
                }
            }
        }

        public string FullBackdropPath => $"https://image.tmdb.org/t/p/w500{BackdropPath}";

       
    }

}
