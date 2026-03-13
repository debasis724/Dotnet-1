using MoviesAppServer.Models;
using System.Numerics;

namespace MoviesAppServer.Repos
{
    public interface IMoviesRepo
    {
        Task<IEnumerable<Movie>> GetAllMovies();
        Task<Movie> GetMovieById(int id);
        Task AddMovie(Movie movie);
        Task UpdateMovie(Movie movie);
        Task DeleteMovie(Movie movie);
    }
}
