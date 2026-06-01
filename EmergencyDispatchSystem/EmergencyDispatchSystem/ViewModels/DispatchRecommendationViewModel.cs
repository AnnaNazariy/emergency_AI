using EmergencyDispatchSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmergencyDispatchSystem.ViewModels;

public class DispatchRecommendationViewModel
{
    public bool Success { get; set; }

    public string? Message { get; set; }

    public Incident? Incident { get; set; }

    public ResponseRule? ResponseRule { get; set; }

    public EmergencyUnit? EmergencyUnit { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Crew? Crew { get; set; }

    public double? DistanceKm { get; set; }

    public int? SelectedEmergencyUnitId { get; set; }

    public int? SelectedVehicleId { get; set; }

    public int? SelectedCrewId { get; set; }

    public string? DispatcherComment { get; set; }

    public List<SelectListItem> EmergencyUnits { get; set; } = new();

    public List<SelectListItem> Vehicles { get; set; } = new();

    public List<SelectListItem> Crews { get; set; } = new();
}