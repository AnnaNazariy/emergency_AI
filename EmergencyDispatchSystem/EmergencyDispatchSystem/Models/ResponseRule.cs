using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class ResponseRule
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Тип події")]
    public string EventType { get; set; } = string.Empty;

    [Display(Name = "Терміновість")]
    public UrgencyLevel UrgencyLevel { get; set; }

    [Display(Name = "Потрібний тип підрозділу")]
    public UnitType RequiredUnitType { get; set; }

    [Display(Name = "Пріоритет")]
    public int Priority { get; set; } = 1;

    [Display(Name = "Активне правило")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Опис")]
    public string? Description { get; set; }
}