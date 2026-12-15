
#nullable disable

using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
namespace MVC.Controllers
{
    [Authorize]
    public class StatusesController : Controller
    {
        private readonly IService<StatusRequest, StatusResponse> _statusService;

        public StatusesController(
            IService<StatusRequest, StatusResponse> statusService)
        {
            _statusService = statusService;
        }

        private void SetViewData()
        {
            // Add related dropdown lists here if needed.
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Statuses
        [AllowAnonymous]
        public IActionResult Index()
        {
            var list = _statusService.List();
            return View(list);
        }

        // GET: Statuses/Details/5
        public IActionResult Details(int id)
        {
            var item = _statusService.Single(id);

            if (item == null)
            {
                SetTempData("Status not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // GET: Statuses/Create
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SetViewData();
            return View();
        }

        // POST: Statuses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]

        public IActionResult Create(StatusRequest status)
        {
            if (ModelState.IsValid)
            {
                var response = _statusService.Add(status);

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
            return View(status);
        }

        // GET: Statuses/Edit/5
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = _statusService.Edit(id);

            if (item == null)
            {
                SetTempData("Status not found.");
                return RedirectToAction(nameof(Index));
            }

            SetViewData();
            return View(item);
        }

        // POST: Statuses/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(StatusRequest status)
        {
            if (ModelState.IsValid)
            {
                var response = _statusService.Update(status);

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
            return View(status);
        }

        // GET: Statuses/Delete/5
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public IActionResult Delete(int id)
        {
            var item = _statusService.Single(id);

            if (item == null)
            {
                SetTempData("Status not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // POST: Statuses/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _statusService.Remove(id);

            SetTempData(response.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}
