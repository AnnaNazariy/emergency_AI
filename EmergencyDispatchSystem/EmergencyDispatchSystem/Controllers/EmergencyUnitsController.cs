using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager,Dispatcher")]
public class EmergencyUnitsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmergencyUnitsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? search,
        UnitType? unitType,
        string sortBy = "name",
        string sortOrder = "asc",
        int page = 1)
    {
        const int pageSize = 10;

        var query = _context.EmergencyUnits
            .Include(x => x.Vehicles)
            .Include(x => x.Crews)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Address.Contains(search));
        }

        if (unitType.HasValue)
        {
            query = query.Where(x => x.UnitType == unitType.Value);
        }

        query = (sortBy, sortOrder) switch
        {
            ("type", "asc") => query.OrderBy(x => x.UnitType),
            ("type", "desc") => query.OrderByDescending(x => x.UnitType),

            ("address", "asc") => query.OrderBy(x => x.Address),
            ("address", "desc") => query.OrderByDescending(x => x.Address),

            ("active", "asc") => query.OrderBy(x => x.IsActive),
            ("active", "desc") => query.OrderByDescending(x => x.IsActive),

            ("name", "desc") => query.OrderByDescending(x => x.Name),

            _ => query.OrderBy(x => x.Name)
        };

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new EmergencyUnitsIndexViewModel
        {
            Items = items,
            Search = search,
            UnitType = unitType,
            SortBy = sortBy,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var unit = await _context.EmergencyUnits
            .Include(x => x.Vehicles)
            .Include(x => x.Crews)
                .ThenInclude(x => x.CrewMembers)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (unit == null)
        {
            return NotFound();
        }

        return View(unit);
    }

    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Create()
    {
        return View(new EmergencyUnit());
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmergencyUnit model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.EmergencyUnits.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Edit(int id)
    {
        var unit = await _context.EmergencyUnits.FindAsync(id);

        if (unit == null)
        {
            return NotFound();
        }

        return View(unit);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmergencyUnit model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.EmergencyUnits.Update(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var unit = await _context.EmergencyUnits
            .Include(x => x.Vehicles)
            .Include(x => x.Crews)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (unit == null)
        {
            return NotFound();
        }

        return View(unit);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var unit = await _context.EmergencyUnits
            .Include(x => x.Vehicles)
            .Include(x => x.Crews)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (unit == null)
        {
            return NotFound();
        }

        if (unit.Vehicles.Any() || unit.Crews.Any())
        {
            ModelState.AddModelError(
                string.Empty,
                "Підрозділ не можна видалити, бо до нього прив’язані машини або екіпажі."
            );

            return View(unit);
        }

        _context.EmergencyUnits.Remove(unit);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var unit = await _context.EmergencyUnits.FindAsync(id);

        if (unit == null)
        {
            return NotFound();
        }

        unit.IsActive = !unit.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}