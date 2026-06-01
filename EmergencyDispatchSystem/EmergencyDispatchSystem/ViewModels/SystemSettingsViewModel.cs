using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class SystemSettingsViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "URL Python AI-сервісу")]
    public string AiServiceBaseUrl { get; set; } = string.Empty;

    [Range(1, 500)]
    [Display(Name = "Максимальна дистанція пошуку, км")]
    public double MaxSearchDistanceKm { get; set; }

    [Range(0, 1)]
    [Display(Name = "Мінімальна впевненість AI")]
    public double MinAiConfidence { get; set; }

    [Display(Name = "Автоматично рекомендувати підрозділ")]
    public bool AutoRecommendUnit { get; set; }

    [Display(Name = "Автоматично рекомендувати машину")]
    public bool AutoRecommendVehicle { get; set; }

    [Required]
    [Display(Name = "Місто за замовчуванням")]
    public string DefaultCity { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Область")]
    public string DefaultRegion { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Країна")]
    public string DefaultCountry { get; set; } = string.Empty;
}