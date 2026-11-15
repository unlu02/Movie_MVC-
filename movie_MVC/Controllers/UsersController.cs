
#nullable disable

using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC.Controllers
{
    public class UsersController : Controller
    {
        private readonly IService<UserRequest, UserResponse> _userService;
        private readonly IService<StatusRequest, StatusResponse> _statusService;
        private readonly IService<RoleRequest, RoleResponse> _roleService;

        public UsersController(
            IService<UserRequest, UserResponse> userService,
            IService<StatusRequest, StatusResponse> statusService,
            IService<RoleRequest, RoleResponse> roleService)
        {
            _userService = userService;
            _statusService = statusService;
            _roleService = roleService;
        }

        private void SetViewData()
        {
            ViewData["StatusId"] = new SelectList(
                _statusService.List(),
                "Id",
                "Title");

            ViewBag.RoleIds = new MultiSelectList(
                _roleService.List(),
                "Id",
                "Name");
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Users
        public IActionResult Index()
        {
            var list = _userService.List();
            return View(list);
        }

        // GET: Users/Details/5
        public IActionResult Details(int id)
        {
            var item = _userService.Single(id);

            if (item == null)
            {
                SetTempData("User not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            SetViewData();
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UserRequest user)
        {
            if (ModelState.IsValid)
            {
                var response = _userService.Add(user);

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
            return View(user);
        }

        // GET: Users/Edit/5
        public IActionResult Edit(int id)
        {
            var item = _userService.Edit(id);

            if (item == null)
            {
                SetTempData("User not found.");
                return RedirectToAction(nameof(Index));
            }

            SetViewData();
            return View(item);
        }

        // POST: Users/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserRequest user)
        {
            if (ModelState.IsValid)
            {
                var response = _userService.Update(user);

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
            return View(user);
        }

        // GET: Users/Delete/5
        public IActionResult Delete(int id)
        {
            var item = _userService.Single(id);

            if (item == null)
            {
                SetTempData("User not found.");
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // POST: Users/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _userService.Remove(id);

            SetTempData(response.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}
