using Peliculas.Entities;

namespace Peliculas.Core
{
    public interface IMovieRepository
    {
        
        Task<int> AddAsync(MovieEntity movieEntity);
        Task<List<MovieEntity>> GetMoviesAsync();
        Task<MovieEntity?> GetMovieAsync(int movieId);
        Task UpdateAsync(MovieEntity movieEntity);
        Task DeleteAsync(int movieId);
        
        
    }
}
