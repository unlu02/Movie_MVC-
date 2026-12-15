
#nullable disable

using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Authorization;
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
        [Authorize]
        public IActionResult Index()
        {
            var list = _userService.List();
            return View(list);
        }

        // GET: Users/Details/5
        [Authorize]
        public IActionResult Details(int id)
        {
            if (IsOwnAccount(id) || User.IsInRole("Admin"))
            {
                var item = _userService.Single(id);

                if (item == null)
                {
                    SetTempData("User not found.");
                    return RedirectToAction(nameof(Index));
                }

                return View(item);
            }
            return Forbid();
        }

        // GET: Users/Create
        [Authorize(Roles = "Admin")]

        public IActionResult Create()
        {
            SetViewData();
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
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
        [Authorize]

        public IActionResult Edit(int id)
        {
            if (!IsOwnAccount(id) && !User.IsInRole("Admin"))
            {
                SetTempData("You are not authorized for this operation!");
                return RedirectToAction(nameof(Index));
            }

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
        [Authorize]
        public IActionResult Edit(UserRequest user)
        {
            if (!IsOwnAccount(user.Id) && !User.IsInRole("Admin"))
            {
                SetTempData("You are not authorized for this operation!");
                return RedirectToAction(nameof(Index));
            }

            // Regular users cannot edit administrative fields.
            if (!User.IsInRole("Admin"))
            {
                ModelState.Remove(nameof(UserRequest.Score));
                ModelState.Remove(nameof(UserRequest.StatusId));
                ModelState.Remove(nameof(UserRequest.RoleIds));

                user.Score = null;
                user.StatusId = null;
                user.RoleIds = null;
            }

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
        [Authorize]

        public IActionResult Delete(int id)
        {
            if (!IsOwnAccount(id) && !User.IsInRole("Admin"))
            {
                SetTempData("You are not authorized for this operation!");
                return RedirectToAction(nameof(Index));
            }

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
        [Authorize]

        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsOwnAccount(id) && !User.IsInRole("Admin"))
            {
                SetTempData("You are not authorized for this operation!");
                return RedirectToAction(nameof(Index));
            }

            bool deletingOwnAccount = IsOwnAccount(id);

            var response = _userService.Remove(id);
            SetTempData(response.Message);

            // If the user deleted their own account, sign them out.
            if (deletingOwnAccount)
            {
                return RedirectToAction("Logout", "Auth");
            }

            return RedirectToAction(nameof(Index));
        }
        private bool IsOwnAccount(int id)
        {
            return id.ToString() == (User.Claims.SingleOrDefault(
                claim => claim.Type == "Id")?.Value ?? string.Empty);
        }
    }
}
