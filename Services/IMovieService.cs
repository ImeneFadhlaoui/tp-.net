using TP4.Models;

namespace TP4.Services
{
    public interface IMovieService
    {
        IEnumerable<Movie> GetAllMovies();
        Movie GetMovieById(int id);

        IEnumerable<Movie> GetMoviesOrderedByTitleAsc();

        IEnumerable<Movie> GetMoviesByGenreName(string genreName);
        IEnumerable<Movie> GetMoviesByGenreId(int genreId);

        IEnumerable<Movie> GetMoviesOrderedByTitleDesc();

        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);

        void DeleteMovie(int id);

    }
}
