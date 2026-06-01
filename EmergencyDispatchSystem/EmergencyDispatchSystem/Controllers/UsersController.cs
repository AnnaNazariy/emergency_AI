using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin")]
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

    public async Task<IActionResult> Index(
        string? search,
        string? role,
        bool? blocked,
        string sortBy = "created",
        string sortOrder = "desc",
        int page = 1)
    {
        const int pageSize = 10;

        var users = await _userManager.Users
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        var items = new List<UserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            items.Add(new UserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                Roles = roles.ToList(),
                IsBlocked = user.IsBlocked,
                CreatedAt = user.CreatedAt
            });
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();

            items = items.Where(x =>
                    x.FullName.ToLower().Contains(search) ||
                    x.Email.ToLower().Contains(search))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            items = items
                .Where(x => x.Roles.Contains(role))
                .ToList();
        }

        if (blocked.HasValue)
        {
            items = items
                .Where(x => x.IsBlocked == blocked.Value)
                .ToList();
        }

        items = (sortBy, sortOrder) switch
        {
            ("name", "asc") => items.OrderBy(x => x.FullName).ToList(),
            ("name", "desc") => items.OrderByDescending(x => x.FullName).ToList(),

            ("email", "asc") => items.OrderBy(x => x.Email).ToList(),
            ("email", "desc") => items.OrderByDescending(x => x.Email).ToList(),

            ("created", "asc") => items.OrderBy(x => x.CreatedAt).ToList(),

            _ => items.OrderByDescending(x => x.CreatedAt).ToList()
        };

        var totalItems = items.Count;

        items = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new UsersIndexViewModel
        {
            Items = items,
            Search = search,
            Role = role,
            Blocked = blocked,
            SortBy = sortBy,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        ViewBag.Roles = await _roleManager.Roles
            .OrderBy(x => x.Name)
            .Select(x => x.Name!)
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> Details(string id)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var model = new UserDetailsViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Roles = roles.ToList(),
            IsBlocked = user.IsBlocked,
            CreatedAt = user.CreatedAt
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = await _roleManager.Roles
            .OrderBy(x => x.Name)
            .Select(x => x.Name!)
            .ToListAsync();

        return View(new CreateUserViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = await GetRolesAsync();
            return View(model);
        }

        var exists = await _userManager.FindByEmailAsync(model.Email);

        if (exists != null)
        {
            ModelState.AddModelError(nameof(model.Email), "Користувач уже існує.");

            ViewBag.Roles = await GetRolesAsync();
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow,
            IsBlocked = false
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            ViewBag.Roles = await GetRolesAsync();
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var model = new EditUserViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Role = roles.FirstOrDefault() ?? "Dispatcher",
            IsBlocked = user.IsBlocked
        };

        ViewBag.Roles = await GetRolesAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = await GetRolesAsync();
            return View(model);
        }

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == model.Id);

        if (user == null)
        {
            return NotFound();
        }

        user.FullName = model.FullName;
        user.Email = model.Email;
        user.UserName = model.Email;
        user.IsBlocked = model.IsBlocked;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            ViewBag.Roles = await GetRolesAsync();
            return View(model);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);

        if (currentRoles.Any())
        {
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ResetPassword(string id)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        return View(new ResetPasswordViewModel
        {
            UserId = user.Id,
            FullName = user.FullName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == model.UserId);

        if (user == null)
        {
            return NotFound();
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var result = await _userManager.ResetPasswordAsync(
            user,
            token,
            model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBlock(string id)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser != null && currentUser.Id == id)
        {
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        user.IsBlocked = !user.IsBlocked;

        await _userManager.UpdateAsync(user);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var model = new UserDetailsViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            Roles = roles.ToList(),
            IsBlocked = user.IsBlocked,
            CreatedAt = user.CreatedAt
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser != null && currentUser.Id == id)
        {
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        await _userManager.DeleteAsync(user);

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<string>> GetRolesAsync()
    {
        return await _roleManager.Roles
            .OrderBy(x => x.Name)
            .Select(x => x.Name!)
            .ToListAsync();
    }
}