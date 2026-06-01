using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class ApiTextIncidentRequest
{
    [Required]
    public string Text { get; set; } = string.Empty;
}