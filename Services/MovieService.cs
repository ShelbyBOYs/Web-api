using Microsoft.AspNetCore.Mvc;
using Web_api.Models;

namespace Web_api.Services
{
    public class MovieService : ImovieService
    {
        private static List<Movie> movies = new List<Movie>
        {
            new Movie { Id = 1, Name = "film1"},
            new Movie { Id = 2, Name = "film2"},

        };
        public List<Movie> GetAll()
        {

            return movies;
        }
        public Movie GetById(int id)
        {
             Movie movie = null;
            foreach (var m in movies)
            {
                if (m.Id == id)
                {
                    movie = m;
                    break;
                }
            }
            return movie;
        }
        public void Create(Movie movie)
        {
            movies.Add(movie);
        }



    }
}
