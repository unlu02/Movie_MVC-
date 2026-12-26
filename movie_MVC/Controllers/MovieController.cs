
#nullable disable

using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace movie_MVC.Controllers
{
    [Authorize]
    public class MovieController : Controller
    {
        private readonly IService<MovieRequest, MovieResponse> _movieService;
        private readonly IService<DirectorRequest, DirectorResponse> _directorService;
        private readonly IService<GenreRequest, GenreResponse> _genreService;

        public MovieController(
            IService<MovieRequest, MovieResponse> movieService,
            IService<DirectorRequest, DirectorResponse> directorService,
            IService<GenreRequest, GenreResponse> genreService)
        {
            _movieService = movieService;
            _directorService = directorService;
            _genreService = genreService;
        }

        private void SetViewData()
        {
            ViewData["DirectorId"] = new SelectList(
                _directorService.Query(),
                "Id",
                "FullNameR");
            ViewBag.GenreIds = new MultiSelectList(
                            _genreService.List(),
                            "Id",
                            "Name");
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Movie
        [AllowAnonymous]
        public IActionResult Index()
        {
            var list = _movieService.Query().ToList();
            return View(list);
        }

        // GET: Movie/Details/5
        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            var item = _movieService.Query()
                .FirstOrDefault(m => m.Id == id);

            if (item == null)
            {
                SetTempData("Movie not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // GET: Movie/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SetViewData();
            return View();
        }

        // POST: Movie/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(MovieRequest movie)
        {
            if (ModelState.IsValid)
            {
                var response = _movieService.Add(movie);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);

                    return RedirectToAction(
                        nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError("", response.Message);
            }

            SetViewData();
            return View(movie);
        }

        // GET: Movie/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = _movieService.Edit(id);

            if (item == null)
            {
                SetTempData("Movie not found.");
                return RedirectToAction(nameof(Index));
            }

            SetViewData();
            return View(item);
        }

        // POST: Movie/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(MovieRequest movie)
        {
            if (ModelState.IsValid)
            {
                var response = _movieService.Update(movie);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);

                    return RedirectToAction(
                        nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError("", response.Message);
            }

            SetViewData();
            return View(movie);
        }

        // GET: Movie/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var item = _movieService.Query()
                .FirstOrDefault(m => m.Id == id);

            if (item == null)
            {
                SetTempData("Movie not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // POST: Movie/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _movieService.Remove(id);

            SetTempData(response.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}
