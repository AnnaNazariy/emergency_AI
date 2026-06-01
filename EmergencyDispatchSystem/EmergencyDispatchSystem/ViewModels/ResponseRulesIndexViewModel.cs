using EmergencyDispatchSystem.Models;

namespace EmergencyDispatchSystem.ViewModels;

public class ResponseRulesIndexViewModel
{
    public List<ResponseRule> Items { get; set; } = new();

    public string? Search { get; set; }
    public string? EventType { get; set; }
    public UrgencyLevel? UrgencyLevel { get; set; }
    public UnitType? RequiredUnitType { get; set; }
    public bool? IsActive { get; set; }

    public string SortBy { get; set; } = "priority";
    public string SortOrder { get; set; } = "asc";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}