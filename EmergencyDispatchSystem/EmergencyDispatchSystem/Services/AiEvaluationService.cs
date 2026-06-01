using System.Net.Http.Json;
using System.Text.Json;
using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Services;

public class AiEvaluationService : IAiEvaluationService
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AiEvaluationService(ApplicationDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    public async Task<(AiClassesViewModel? Result, string? Error)> GetClassesAsync()
    {
        return await GetAsync<AiClassesViewModel>("/classes");
    }

    public async Task<(AiEvaluationResultViewModel? Result, string? Error)> EvaluateZeroShotAsync()
    {
        return await PostAsync<AiEvaluationResultViewModel>("/evaluate-zero-shot");
    }

    public async Task<(AiEvaluationResultViewModel? Result, string? Error)> EvaluateTrainedAsync()
    {
        return await PostAsync<AiEvaluationResultViewModel>("/evaluate-trained");
    }

    public async Task<(AiEvaluationAllViewModel? Result, string? Error)> EvaluateAllAsync()
    {
        return await PostAsync<AiEvaluationAllViewModel>("/evaluate-all");
    }

    private async Task<(T? Result, string? Error)> GetAsync<T>(string endpoint)
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();
            var response = await _httpClient.GetAsync($"{baseUrl}{endpoint}");

            if (!response.IsSuccessStatusCode)
            {
                return (default, await response.Content.ReadAsStringAsync());
            }

            var result = await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
            return (result, null);
        }
        catch (Exception ex)
        {
            return (default, ex.Message);
        }
    }

    private async Task<(T? Result, string? Error)> PostAsync<T>(string endpoint)
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();
            var response = await _httpClient.PostAsync($"{baseUrl}{endpoint}", null);

            if (!response.IsSuccessStatusCode)
            {
                return (default, await response.Content.ReadAsStringAsync());
            }

            var result = await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
            return (result, null);
        }
        catch (Exception ex)
        {
            return (default, ex.Message);
        }
    }

    private async Task<string> GetAiBaseUrlAsync()
    {
        var settings = await _context.SystemSettings.FirstAsync();
        return settings.AiServiceBaseUrl.TrimEnd('/');
    }
}