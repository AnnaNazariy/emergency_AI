using EmergencyDispatchSystem.ViewModels;

namespace EmergencyDispatchSystem.Services;

public interface IAiTrainingService
{
    Task<(AiTrainingSamplesInfoViewModel? Result, string? Error)> GetSamplesInfoAsync();

    Task<(AiTrainingStatusViewModel? Result, string? Error)> GetTrainingStatusAsync();

    Task<(bool Success, string? Error)> AddTrainingSampleAsync(AiTrainingSampleRequestViewModel model);

    Task<(bool Success, string? Error)> StartTrainingAsync();
}