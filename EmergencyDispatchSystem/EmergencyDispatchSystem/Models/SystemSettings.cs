using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class SystemSettings
{
    public int Id { get; set; }

    [Display(Name = "URL Python AI-сервісу")]
    public string AiServiceBaseUrl { get; set; } = "http://127.0.0.1:8000";

    [Display(Name = "Автоматично рекомендувати підрозділ")]
    public bool AutoRecommendUnit { get; set; } = true;

    [Display(Name = "Автоматично рекомендувати машину")]
    public bool AutoRecommendVehicle { get; set; } = true;

    [Display(Name = "Максимальна відстань пошуку, км")]
    public double MaxSearchDistanceKm { get; set; } = 30;

    [Display(Name = "Мінімальна впевненість AI")]
    public double MinAiConfidence { get; set; } = 0.6;

    [Display(Name = "Оновлено")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Місто за замовчуванням")]
    public string DefaultCity { get; set; } = "Чернівці";

    [Display(Name = "Область")]
    public string DefaultRegion { get; set; } = "Чернівецька область";

    [Display(Name = "Країна")]
    public string DefaultCountry { get; set; } = "Україна";
}