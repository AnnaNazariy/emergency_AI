using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class CreateTextIncidentViewModel
{
    [Required(ErrorMessage = "Введіть текст звернення.")]
    [Display(Name = "Текст звернення")]
    public string Text { get; set; } = string.Empty;
}