using Microsoft.AspNetCore.Mvc;
using Web_api.Models;
using Web_api.Services;

namespace Web_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly ImovieService _movieService;

        public MoviesController(ImovieService movieService)
        {
            _movieService = movieService;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            var  movies = _movieService.GetAll();
            return Ok(movies);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
           
            var movie = _movieService.GetById(id);
            if ( movie == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(movie);
            }
                
        }
        [HttpPost]
        public IActionResult Create(Movie movie) {

            _movieService.Create(movie);

            return Created("", movie);


        }

    }
}
