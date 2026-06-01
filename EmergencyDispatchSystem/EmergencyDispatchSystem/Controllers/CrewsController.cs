using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager,Dispatcher")]
public class CrewsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CrewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? search,
        CrewStatus? status,
        int? emergencyUnitId,
        string sortBy = "name",
        string sortOrder = "asc",
        int page = 1)
    {
        const int pageSize = 10;

        var query = _context.Crews
            .Include(x => x.EmergencyUnit)
            .Include(x => x.CrewMembers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.EmergencyUnit!.Name.Contains(search));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (emergencyUnitId.HasValue)
        {
            query = query.Where(x => x.EmergencyUnitId == emergencyUnitId.Value);
        }

        query = (sortBy, sortOrder) switch
        {
            ("status", "asc") => query.OrderBy(x => x.Status),
            ("status", "desc") => query.OrderByDescending(x => x.Status),

            ("unit", "asc") => query.OrderBy(x => x.EmergencyUnit!.Name),
            ("unit", "desc") => query.OrderByDescending(x => x.EmergencyUnit!.Name),

            ("members", "asc") => query.OrderBy(x => x.CrewMembers.Count),
            ("members", "desc") => query.OrderByDescending(x => x.CrewMembers.Count),

            ("name", "desc") => query.OrderByDescending(x => x.Name),

            _ => query.OrderBy(x => x.Name)
        };

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new CrewsIndexViewModel
        {
            Items = items,
            Search = search,
            Status = status,
            EmergencyUnitId = emergencyUnitId,
            Units = await _context.EmergencyUnits.OrderBy(x => x.Name).ToListAsync(),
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
        var crew = await _context.Crews
            .Include(x => x.EmergencyUnit)
            .Include(x => x.CrewMembers)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (crew == null)
        {
            return NotFound();
        }

        ViewBag.AddMemberModel = new AddCrewMemberViewModel
        {
            CrewId = crew.Id
        };

        return View(crew);
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create()
    {
        await LoadUnitsAsync();
        return View(new Crew());
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Crew model)
    {
        if (!ModelState.IsValid)
        {
            await LoadUnitsAsync();
            return View(model);
        }

        _context.Crews.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Edit(int id)
    {
        var crew = await _context.Crews.FindAsync(id);

        if (crew == null)
        {
            return NotFound();
        }

        await LoadUnitsAsync();
        return View(crew);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Crew model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadUnitsAsync();
            return View(model);
        }

        _context.Crews.Update(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var crew = await _context.Crews
            .Include(x => x.EmergencyUnit)
            .Include(x => x.CrewMembers)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (crew == null)
        {
            return NotFound();
        }

        return View(crew);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var crew = await _context.Crews
            .Include(x => x.DispatchAssignments)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (crew == null)
        {
            return NotFound();
        }

        if (crew.DispatchAssignments.Any())
        {
            ModelState.AddModelError(string.Empty, "Екіпаж не можна видалити, бо він уже використовується в диспетчеризації.");
            return View(crew);
        }

        _context.Crews.Remove(crew);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Dispatcher")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, CrewStatus status)
    {
        var crew = await _context.Crews.FindAsync(id);

        if (crew == null)
        {
            return NotFound();
        }

        crew.Status = status;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(AddCrewMemberViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Details), new { id = model.CrewId });
        }

        var crewExists = await _context.Crews.AnyAsync(x => x.Id == model.CrewId);

        if (!crewExists)
        {
            return NotFound();
        }

        var member = new CrewMember
        {
            CrewId = model.CrewId,
            FullName = model.FullName,
            Position = model.Position,
            PhoneNumber = model.PhoneNumber,
            IsActive = true
        };

        _context.CrewMembers.Add(member);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = model.CrewId });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMemberActive(int id)
    {
        var member = await _context.CrewMembers.FindAsync(id);

        if (member == null)
        {
            return NotFound();
        }

        member.IsActive = !member.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = member.CrewId });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await _context.CrewMembers.FindAsync(id);

        if (member == null)
        {
            return NotFound();
        }

        var crewId = member.CrewId;

        _context.CrewMembers.Remove(member);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = crewId });
    }

    private async Task LoadUnitsAsync()
    {
        ViewBag.EmergencyUnits = new SelectList(
            await _context.EmergencyUnits
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync(),
            "Id",
            "Name"
        );
    }
}