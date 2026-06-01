using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class AddCrewMemberViewModel
{
    public int CrewId { get; set; }

    [Required(ErrorMessage = "Введіть ПІБ.")]
    [Display(Name = "ПІБ")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть посаду.")]
    [Display(Name = "Посада")]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "Телефон")]
    public string? PhoneNumber { get; set; }
}