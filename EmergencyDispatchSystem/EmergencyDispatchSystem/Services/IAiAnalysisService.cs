using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Http;

namespace EmergencyDispatchSystem.Services;

public interface IAiAnalysisService
{
    Task<(AiAnalysisResultDto? Result, string? Error)> AnalyzeTextAsync(string text);

    Task<(AiAnalysisResultDto? Result, string? Error)> AnalyzeCallAsync(IFormFile file);
}