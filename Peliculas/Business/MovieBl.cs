using Peliculas.Core;
using Peliculas.Dtos;
using Peliculas.Entities;

namespace Peliculas.Business
{
    public class MovieBl
    {
        private readonly IMovieRepository _movieRepository;
        public MovieBl(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<MovieDto> GetMovieAsync(int movieId)
        {
            return null;   
        }
        public async Task<List<MovieDto>> GetMoviesAsync()
        {
            List<MovieEntity> entities;
            List<MovieDto> dtos;

            entities = await _movieRepository.GetMoviesAsync();
            dtos = entities.Select(m => new MovieDto
            {
                Id = m.Id,
                Date = m.Date,
                EncodeKey = m.EncodeKey,
                IsWatched = m.IsWatched,
                Sinopsis = m.Sinopsis,
                Title = m.Title,
            }).ToList();

            return dtos;
        }
        public async Task UpdateAsync(int movieId, MovieDtoIn movie)
        {

        }
        public async Task DeleteAsync(int movieId)
        {
        }

        public async Task<int> AddAsync(MovieDtoIn movie)
        {
            int id;
            MovieEntity entity;
            entity = new MovieEntity
            {
                EncodeKey = movie.EncodeKey,
                Sinopsis = movie.Sinopsis,
                Title = movie.Title,
                IsActivate = true
            };
            id = await _movieRepository.AddAsync(entity);
            return id;
        }
    }
}
