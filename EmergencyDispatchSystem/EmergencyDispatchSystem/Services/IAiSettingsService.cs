using EmergencyDispatchSystem.ViewModels;

namespace EmergencyDispatchSystem.Services;

public interface IAiSettingsService
{
    Task<AiHealthViewModel> CheckHealthAsync();

    Task<AiSettingsViewModel?> GetSettingsAsync();

    Task<(bool Success, string? Error)> UpdateSettingsAsync(AiSettingsViewModel model);
}