using EmergencyDispatchSystem.ViewModels;

namespace EmergencyDispatchSystem.Services;

public interface IAiEvaluationService
{
    Task<(AiClassesViewModel? Result, string? Error)> GetClassesAsync();

    Task<(AiEvaluationResultViewModel? Result, string? Error)> EvaluateZeroShotAsync();

    Task<(AiEvaluationResultViewModel? Result, string? Error)> EvaluateTrainedAsync();

    Task<(AiEvaluationAllViewModel? Result, string? Error)> EvaluateAllAsync();
}