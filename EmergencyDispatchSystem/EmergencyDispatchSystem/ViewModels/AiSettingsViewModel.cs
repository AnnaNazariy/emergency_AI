using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class AiSettingsViewModel
{
    [Display(Name = "Основний режим класифікатора")]
    public string DefaultClassifierMode { get; set; } = "trained";

    [Range(0, 1)]
    [Display(Name = "Поріг попередження")]
    public double ConfidenceWarningThreshold { get; set; } = 0.6;

    [Display(Name = "Витягування адреси")]
    public bool AddressExtractionEnabled { get; set; }

    [Display(Name = "API донавчання")]
    public bool TrainingApiEnabled { get; set; }
}