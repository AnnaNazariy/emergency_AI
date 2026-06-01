using EmergencyDispatchSystem.Models;

namespace EmergencyDispatchSystem.ViewModels;

public class VehiclesIndexViewModel
{
    public List<Vehicle> Items { get; set; } = new();

    public string? Search { get; set; }
    public UnitType? VehicleType { get; set; }
    public VehicleStatus? Status { get; set; }
    public int? EmergencyUnitId { get; set; }

    public List<EmergencyUnit> Units { get; set; } = new();

    public string SortBy { get; set; } = "name";
    public string SortOrder { get; set; } = "asc";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}