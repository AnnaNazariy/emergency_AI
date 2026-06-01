using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class CrewMember
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "ПІБ")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Посада")]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "Телефон")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Активний")]
    public bool IsActive { get; set; } = true;

    public int CrewId { get; set; }

    public Crew? Crew { get; set; }
}