using MoviesAppServer.Models;
using System.Numerics;

namespace MoviesAppServer.Repos
{
    public class MoviesRepo : IMoviesRepo
    {
        private static List<Movie> movies = new List<Movie>
        {
            new Movie
                {
                    MId = 1,
                    MName = "Inception",
                    StarCast = new List<string> { "Leonardo DiCaprio", "Joseph Gordon-Levitt", "Elliot Page" },
                    Producer = "Christopher Nolan",
                    Director = "Christopher Nolan",
                    ReleaseDate = new DateOnly(2010, 7, 16)
                },
            new Movie
                {
                    MId = 2,
                    MName = "The Dark Knight",
                    StarCast = new List<string> { "Christian Bale", "Heath Ledger", "Aaron Eckhart" },
                    Producer = "Emma Thomas",
                    Director = "Christopher Nolan",
                    ReleaseDate = new DateOnly(2008, 7, 18)
                },
            new Movie
                {
                    MId = 3,
                    MName = "Interstellar",
                    StarCast = new List<string> { "Matthew McConaughey", "Anne Hathaway", "Jessica Chastain" },
                    Producer = "Emma Thomas",
                    Director = "Christopher Nolan",
                    ReleaseDate = new DateOnly(2014, 11, 7)
                }

        };
        public async Task AddMovie(Movie movie)
        {
            movies.Add(movie);
            await Task.CompletedTask;
        }

        public async Task DeleteMovie(Movie movie)
        {
            movies.Remove(movie);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Movie>> GetAllMovies()
        {
            return await Task.FromResult(movies.ToList());
        }

        public async Task<Movie> GetMovieById(int id)
        {
            var movie = movies.SingleOrDefault(p => p.MId == id);
            return await Task.FromResult(movie);
        }

        public async Task UpdateMovie(Movie movie)
        {
            Movie extMovie = movies.SingleOrDefault(m => m.MId == movie.MId);
            extMovie.MName = movie.MName;
            extMovie.StarCast = movie.StarCast;
            extMovie.Producer = movie.Producer;
            extMovie.Director = movie.Director;
            extMovie.ReleaseDate = movie.ReleaseDate;
            await Task.CompletedTask;
        }
    }
}

