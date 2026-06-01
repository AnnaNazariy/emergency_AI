using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class ResponseRulesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ResponseRulesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? search,
        string? eventType,
        UrgencyLevel? urgencyLevel,
        UnitType? requiredUnitType,
        bool? isActive,
        string sortBy = "priority",
        string sortOrder = "asc",
        int page = 1)
    {
        const int pageSize = 10;

        var query = _context.ResponseRules.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.EventType.Contains(search) ||
                (x.Description != null && x.Description.Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(x => x.EventType == eventType);
        }

        if (urgencyLevel.HasValue)
        {
            query = query.Where(x => x.UrgencyLevel == urgencyLevel.Value);
        }

        if (requiredUnitType.HasValue)
        {
            query = query.Where(x => x.RequiredUnitType == requiredUnitType.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        query = (sortBy, sortOrder) switch
        {
            ("event", "asc") => query.OrderBy(x => x.EventType),
            ("event", "desc") => query.OrderByDescending(x => x.EventType),

            ("urgency", "asc") => query.OrderBy(x => x.UrgencyLevel),
            ("urgency", "desc") => query.OrderByDescending(x => x.UrgencyLevel),

            ("unit", "asc") => query.OrderBy(x => x.RequiredUnitType),
            ("unit", "desc") => query.OrderByDescending(x => x.RequiredUnitType),

            ("active", "asc") => query.OrderBy(x => x.IsActive),
            ("active", "desc") => query.OrderByDescending(x => x.IsActive),

            ("priority", "desc") => query.OrderByDescending(x => x.Priority),

            _ => query.OrderBy(x => x.Priority)
        };

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new ResponseRulesIndexViewModel
        {
            Items = items,
            Search = search,
            EventType = eventType,
            UrgencyLevel = urgencyLevel,
            RequiredUnitType = requiredUnitType,
            IsActive = isActive,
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
        var rule = await _context.ResponseRules.FirstOrDefaultAsync(x => x.Id == id);

        if (rule == null)
        {
            return NotFound();
        }

        return View(rule);
    }

    public IActionResult Create()
    {
        return View(new ResponseRule
        {
            IsActive = true,
            Priority = 1
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ResponseRule model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var duplicateExists = await _context.ResponseRules.AnyAsync(x =>
            x.EventType == model.EventType &&
            x.UrgencyLevel == model.UrgencyLevel &&
            x.RequiredUnitType == model.RequiredUnitType);

        if (duplicateExists)
        {
            ModelState.AddModelError(string.Empty, "Таке правило вже існує.");
            return View(model);
        }

        _context.ResponseRules.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var rule = await _context.ResponseRules.FindAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        return View(rule);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ResponseRule model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var duplicateExists = await _context.ResponseRules.AnyAsync(x =>
            x.Id != model.Id &&
            x.EventType == model.EventType &&
            x.UrgencyLevel == model.UrgencyLevel &&
            x.RequiredUnitType == model.RequiredUnitType);

        if (duplicateExists)
        {
            ModelState.AddModelError(string.Empty, "Таке правило вже існує.");
            return View(model);
        }

        _context.ResponseRules.Update(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var rule = await _context.ResponseRules.FirstOrDefaultAsync(x => x.Id == id);

        if (rule == null)
        {
            return NotFound();
        }

        return View(rule);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var rule = await _context.ResponseRules.FindAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        _context.ResponseRules.Remove(rule);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var rule = await _context.ResponseRules.FindAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        rule.IsActive = !rule.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}