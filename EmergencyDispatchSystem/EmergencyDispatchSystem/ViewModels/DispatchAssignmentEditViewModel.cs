using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmergencyDispatchSystem.ViewModels;

public class DispatchAssignmentEditViewModel
{
    public int Id { get; set; }

    public int IncidentId { get; set; }

    public string IncidentTitle { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Підрозділ")]
    public int EmergencyUnitId { get; set; }

    [Required]
    [Display(Name = "Машина")]
    public int VehicleId { get; set; }

    [Required]
    [Display(Name = "Екіпаж")]
    public int CrewId { get; set; }

    [Display(Name = "Коментар диспетчера")]
    public string? DispatcherComment { get; set; }

    public List<SelectListItem> EmergencyUnits { get; set; } = new();

    public List<SelectListItem> Vehicles { get; set; } = new();

    public List<SelectListItem> Crews { get; set; } = new();
}