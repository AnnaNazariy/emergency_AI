using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class DispatchAssignment
{
    public int Id { get; set; }

    public int IncidentId { get; set; }

    public Incident? Incident { get; set; }

    public int? EmergencyUnitId { get; set; }

    public EmergencyUnit? EmergencyUnit { get; set; }

    public int? VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public int? CrewId { get; set; }

    public Crew? Crew { get; set; }

    [Display(Name = "Статус")]
    public AssignmentStatus Status { get; set; } = AssignmentStatus.Recommended;

    [Display(Name = "Відстань, км")]
    public double? DistanceKm { get; set; }

    [Display(Name = "Коментар диспетчера")]
    public string? DispatcherComment { get; set; }

    [Display(Name = "Створено")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Підтверджено")]
    public DateTime? ConfirmedAt { get; set; }

    [Display(Name = "Завершено")]
    public DateTime? CompletedAt { get; set; }
}