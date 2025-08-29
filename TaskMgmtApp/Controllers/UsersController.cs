using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskMgmtApp.Models;
using TaskMgmtApp.Services;
using TaskMgmtApp.ViewModels;

namespace TaskMgmtApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;

        public UsersController(UserManager<ApplicationUser> userManager, IFileService fileService)
        {
            _userManager = userManager;
            _fileService = fileService;
        }

        // GET: Users
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        // GET: Users/Create
        public IActionResult Create() => View();

        // POST: Users/Create
        [HttpPost]
        public async Task<IActionResult> Create(UserVm model)
        {
            //if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email
            };

            if (model.ProfilePhoto != null)
            {
                user.ProfilePhotoPath = await _fileService.SaveFileAsync(model.ProfilePhoto, "uploads");
            }

            var result = await _userManager.CreateAsync(user, "Default@123"); // set password logic
            if (result.Succeeded)
                return RedirectToAction(nameof(Index));

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var vm = new UserVm
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                ExistingProfilePhotoPath = user.ProfilePhotoPath
            };

            return View(vm);
        }

        // POST: Users/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(UserVm model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            user.UserName = model.UserName;
            user.Email = model.Email;

            if (model.ProfilePhoto != null)
            {
                if (!string.IsNullOrEmpty(user.ProfilePhotoPath))
                    _fileService.DeleteFile(user.ProfilePhotoPath);

                user.ProfilePhotoPath = await _fileService.SaveFileAsync(model.ProfilePhoto, "uploads");
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
                return RedirectToAction(nameof(Index));

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (!string.IsNullOrEmpty(user.ProfilePhotoPath))
                _fileService.DeleteFile(user.ProfilePhotoPath);

            await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Index));
        }
    }
}
