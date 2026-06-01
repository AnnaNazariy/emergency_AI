using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class Crew
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Назва екіпажу")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Статус")]
    public CrewStatus Status { get; set; } = CrewStatus.Available;

    public int EmergencyUnitId { get; set; }

    public EmergencyUnit? EmergencyUnit { get; set; }

    public ICollection<CrewMember> CrewMembers { get; set; } = new List<CrewMember>();

    public ICollection<DispatchAssignment> DispatchAssignments { get; set; } = new List<DispatchAssignment>();
}