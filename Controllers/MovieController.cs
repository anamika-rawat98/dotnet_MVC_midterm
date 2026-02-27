//Name: Anamika Rawat
//Student ID - 9087089

using Microsoft.AspNetCore.Mvc;
using MoviesApp.Models;
using MoviesApp.Repository;

namespace MoviesApp.Controllers
{
    public class MovieController : Controller
    {
        // TODO: Replace it with a Repository injected through the constructor.
        private readonly IMovieRepository _movieRepository;

        // TODO: After implementing Repository, delete this constructor.
        public MovieController(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        // TODO: After Repository implementation, this method must call repository.GetById(id)
        // TODO: Validate the id before searching.
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var result = _movieRepository.GetById(id);
            if (result == null)
            {
                return NotFound();
            }

            return View("GetById", result);
        }

        public IActionResult Details(int id)
        {
            return GetById(id);
        }

        // TODO: After Repository implementation, this must call repository.GetAll()
        public IActionResult Index()
        {
            var movies = _movieRepository.GetAll();
            return View("Index", movies);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            _movieRepository.Add(movie);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var movie = _movieRepository.GetById(id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Movie movie)
        {
            if (id != movie.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            _movieRepository.Update(movie);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var movie = _movieRepository.GetById(id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _movieRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // TODO: Students must implement Add, Edit, Delete actions (GET + POST)
        // TODO: All CRUD actions must use the repository.
    }
}
