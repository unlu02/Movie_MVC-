using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    /// <summary>
    /// Watchlist (session) operations of the authenticated user.
    /// </summary>
    [Authorize] // Any authenticated user (Admin or User) can have a watchlist.
    public class MovieSessionController : Controller
    {
        private readonly MovieSessionService _movieSessionService;

        public MovieSessionController(MovieSessionService movieSessionService)
        {
            _movieSessionService = movieSessionService;
        }

        // GET: MovieSession
        public IActionResult Index()
        {
            return View(_movieSessionService.Get());
        }

        // POST: MovieSession/Add
        // State changing actions are POST so they can't be triggered by a link.
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Add(int movieId)
        {
            var response = _movieSessionService.Add(movieId);
            TempData["Message"] = response.Message;
            return RedirectToAction("Index", "Movie");
        }

        // POST: MovieSession/Remove
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Remove(int movieId)
        {
            var response = _movieSessionService.Remove(movieId);
            TempData["Message"] = response.Message;
            return RedirectToAction(nameof(Index));
        }

        // POST: MovieSession/Clear
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            var response = _movieSessionService.Clear();
            TempData["Message"] = response.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
