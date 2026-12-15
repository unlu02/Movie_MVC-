
#nullable disable

using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace MVC.Controllers
{
    [Authorize]
    public class GenreController : Controller
    {
        private readonly IService<GenreRequest, GenreResponse> _genreService;

        public GenreController(
            IService<GenreRequest, GenreResponse> genreService)
        {
            _genreService = genreService;
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Genre
        public IActionResult Index()
        {
            var list = _genreService.Query().ToList();
            return View(list);
        }

        // GET: Genre/Details/5
        public IActionResult Details(int id)
        {
            var item = _genreService.Query()
                .FirstOrDefault(g => g.Id == id);

            if (item == null)
            {
                SetTempData("Genre not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // GET: Genre/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Genre/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(GenreRequest genre)
        {
            if (ModelState.IsValid)
            {
                var response = _genreService.Add(genre);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);

                    return RedirectToAction(
                        nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError("", response.Message);
            }

            return View(genre);
        }

        // GET: Genre/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = _genreService.Edit(id);

            if (item == null)
            {
                SetTempData("Genre not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // POST: Genre/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(GenreRequest genre)
        {
            if (ModelState.IsValid)
            {
                var response = _genreService.Update(genre);

                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);

                    return RedirectToAction(
                        nameof(Details),
                        new { id = response.Id });
                }

                ModelState.AddModelError("", response.Message);
            }

            return View(genre);
        }

        // GET: Genre/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var item = _genreService.Query()
                .FirstOrDefault(g => g.Id == id);

            if (item == null)
            {
                SetTempData("Genre not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // POST: Genre/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _genreService.Remove(id);

            SetTempData(response.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}
