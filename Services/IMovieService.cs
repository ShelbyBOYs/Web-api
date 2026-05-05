using Microsoft.AspNetCore.Mvc;
using Web_api.Models;

namespace Web_api.Services
{
    public interface ImovieService
    {
        List<Movie> GetAll();
        Movie GetById(int id);
        void Create(Movie movie);
    }
}
