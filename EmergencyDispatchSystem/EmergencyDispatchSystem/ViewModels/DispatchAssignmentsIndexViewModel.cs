using EmergencyDispatchSystem.Models;

namespace EmergencyDispatchSystem.ViewModels;

public class DispatchAssignmentsIndexViewModel
{
    public List<DispatchAssignment> Items { get; set; } = new();

    public string? Search { get; set; }

    public AssignmentStatus? Status { get; set; }

    public string SortBy { get; set; } = "created";

    public string SortOrder { get; set; } = "desc";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalItems { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}