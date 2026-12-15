
using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace movie_MVC.Controllers
{
    [Authorize]
    public class DirectorController : Controller
    {
        private readonly IService<DirectorRequest, DirectorResponse> _directorService;

        public DirectorController(
            IService<DirectorRequest, DirectorResponse> directorService)
        {
            _directorService = directorService;
        }

        public IActionResult Index()
        {
            var directors = _directorService.Query().ToList();

            return View(directors);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(DirectorRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var result = _directorService.Add(request);

            if (!result.IsSuccessful)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(request);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var request = _directorService.Edit(id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(DirectorRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var result = _directorService.Update(request);

            if (!result.IsSuccessful)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(request);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var director = _directorService.Query()
                .FirstOrDefault(d => d.Id == id);

            if (director == null)
                return NotFound();

            return View(director);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var director = _directorService.Query()
                .FirstOrDefault(d => d.Id == id);

            if (director == null)
                return NotFound();

            return View(director);
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _directorService.Remove(id);

            if (!result.IsSuccessful)
            {
                TempData["Message"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["Message"] = result.Message;
            return RedirectToAction(nameof(Index));
        }


    }
}
