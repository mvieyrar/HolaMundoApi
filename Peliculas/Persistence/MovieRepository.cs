using Microsoft.EntityFrameworkCore;
using Peliculas.Contexts;
using Peliculas.Core;
using Peliculas.Entities;

namespace Peliculas.Persistence
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _appDbContext;

        public MovieRepository(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }

        public async Task<int> AddAsync(MovieEntity movieEntity)
        {
            _appDbContext.Movie.Add(movieEntity);
            await _appDbContext.SaveChangesAsync();
            return movieEntity.Id;
        }

        public async Task<List<MovieEntity>> GetMoviesAsync()
        {
            List<MovieEntity> movies;
            movies = await _appDbContext.Movie.Where(m => m.IsActivate == true).ToListAsync();
            return movies;
        }

        //Forma simplificada de la funcion GetMoviesAsync
        public async Task<List<MovieEntity>> GetMoviesAsync2() => await _appDbContext.Movie.Where(m => m.IsActivate == true).ToListAsync();


        public async Task<MovieEntity?> GetMovieAsync(int movieId)
        {
            return new MovieEntity();
        }

        public async Task UpdateAsync(MovieEntity movieEntity)
        {
            
        }

        public async Task DeleteAsync(int movieId)
        {
            
        }
    }
}
