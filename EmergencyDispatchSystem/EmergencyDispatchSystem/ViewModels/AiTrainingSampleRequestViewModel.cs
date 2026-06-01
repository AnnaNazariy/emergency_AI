using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class AiTrainingSampleRequestViewModel
{
    [Required]
    [Display(Name = "Текст прикладу")]
    public string Text { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Тип події")]
    public string Event_Type { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Рівень терміновості")]
    public string Urgency_Level { get; set; } = string.Empty;
}