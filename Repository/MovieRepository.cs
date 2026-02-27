using System.Collections.Generic;
using System.Linq;
using MoviesApp.data;
using MoviesApp.Models;

namespace MoviesApp.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MoviesDBContext _context;

        public MovieRepository(MoviesDBContext context)
        {
            _context = context;
        }

        public List<Movie> GetAll() => _context.Movies.ToList();

        public Movie? GetById(int id) => _context.Movies.FirstOrDefault(m => m.Id == id);

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }

        public void Update(Movie movie)
        {
            var existingMovie = _context.Movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existingMovie == null) return;

            existingMovie.Title = movie.Title;
            existingMovie.ReleaseYear = movie.ReleaseYear;
            existingMovie.Genre = movie.Genre;
            existingMovie.ImgUrl = movie.ImgUrl;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return;

            _context.Movies.Remove(movie);
            _context.SaveChanges();
        }
    }
}
