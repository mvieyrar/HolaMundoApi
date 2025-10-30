using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Peliculas.Business;
using Peliculas.Dtos;

namespace Peliculas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MovieBl _movieBl;
                
        public MoviesController(MovieBl movieBl)
        {
            this._movieBl = movieBl;
        }
                

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var movies = await _movieBl.GetMoviesAsync();
            return Ok(movies);
        }

        [HttpPost]        
        public async Task<IActionResult> AddAsync(MovieDtoIn movie)
        {
            /*await _movieBl.AddAsync(movie);
            return Ok(new { Message = "Movie added successfully" });*/
            int id;
            id = await _movieBl.AddAsync(movie);
            //Objeto anónimo
            //return Ok(new { Id = id });
            return Created("",new { Id = id });

        }

        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int movieId, MovieDtoIn movie)
        {
            await _movieBl.UpdateAsync(movieId, movie);
            return Accepted(new { Message = "Movie update" });
        }
    }
}
