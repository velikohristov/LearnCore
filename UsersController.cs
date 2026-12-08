using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Models;
using System.Security.Claims;

namespace ProjectManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();

            return View(users);
        }

        // GET: Admin/Users/Edit/userId
        public async Task<IActionResult> Edit(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = new[] { "User", "Administrator" };

            ViewBag.Roles = new SelectList(
                roles,
                await GetUserRoleAsync(user));

            return View(user);
        }

        // POST: Admin/Users/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            string roleName)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (roleName != "User" && roleName != "Administrator")
            {
                return BadRequest();
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                return BadRequest();
            }

            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (user.Id == currentUserId &&
                roleName != "Administrator")
            {
                ModelState.AddModelError(
                    "",
                    "Не можете да премахнете собствената си администраторска роля.");

                ViewBag.Roles = new SelectList(
                    new[] { "User", "Administrator" },
                    "Administrator");

                return View(user);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeResult = await _userManager.RemoveFromRolesAsync(
                user,
                currentRoles);

            if (!removeResult.Succeeded)
            {
                foreach (var error in removeResult.Errors)
                    ModelState.AddModelError("", error.Description);

                ViewBag.Roles = new SelectList(
                    new[] { "User", "Administrator" },
                    roleName);

                return View(user);
            }

            var addResult = await _userManager.AddToRoleAsync(
                user,
                roleName);

            if (!addResult.Succeeded)
            {
                foreach (var error in addResult.Errors)
                    ModelState.AddModelError("", error.Description);

                ViewBag.Roles = new SelectList(
                    new[] { "User", "Administrator" },
                    roleName);

                return View(user);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string> GetUserRoleAsync(
            ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return roles.FirstOrDefault() ?? "User";
        }
    }
}