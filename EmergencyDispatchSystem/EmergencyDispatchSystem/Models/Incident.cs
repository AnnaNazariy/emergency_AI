using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class Incident
{
    public int Id { get; set; }

    [Display(Name = "Текст звернення")]
    public string? OriginalText { get; set; }

    [Display(Name = "Розпізнаний текст")]
    public string Transcript { get; set; } = string.Empty;

    [Display(Name = "Тип події")]
    public string EventType { get; set; } = string.Empty;

    [Display(Name = "Тип події українською")]
    public string EventTypeUk { get; set; } = string.Empty;

    [Display(Name = "Терміновість")]
    public UrgencyLevel UrgencyLevel { get; set; }

    [Display(Name = "Впевненість AI")]
    public double Confidence { get; set; }

    [Display(Name = "Визначена адреса")]
    public string? DetectedAddress { get; set; }

    [Display(Name = "Широта")]
    public double? Latitude { get; set; }

    [Display(Name = "Довгота")]
    public double? Longitude { get; set; }

    [Display(Name = "Джерело")]
    public IncidentSource Source { get; set; } = IncidentSource.Text;

    [Display(Name = "Статус")]
    public IncidentStatus Status { get; set; } = IncidentStatus.New;

    [Display(Name = "Попередження")]
    public string? Warning { get; set; }

    [Display(Name = "Створено")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DispatchAssignment> DispatchAssignments { get; set; } = new List<DispatchAssignment>();
}