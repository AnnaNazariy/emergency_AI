using System.Net.Http.Json;
using System.Text.Json;
using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Services;

public class AiTrainingService : IAiTrainingService
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AiTrainingService(ApplicationDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    public async Task<(AiTrainingSamplesInfoViewModel? Result, string? Error)> GetSamplesInfoAsync()
    {
        return await GetAsync<AiTrainingSamplesInfoViewModel>("/training-samples-info");
    }

    public async Task<(AiTrainingStatusViewModel? Result, string? Error)> GetTrainingStatusAsync()
    {
        return await GetAsync<AiTrainingStatusViewModel>("/training-status");
    }

    public async Task<(bool Success, string? Error)> AddTrainingSampleAsync(AiTrainingSampleRequestViewModel model)
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();

            var request = new
            {
                text = model.Text,
                event_type = model.Event_Type,
                urgency_level = model.Urgency_Level
            };

            var response = await _httpClient.PostAsJsonAsync($"{baseUrl}/training-samples", request);

            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            return (false, await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> StartTrainingAsync()
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();
            var response = await _httpClient.PostAsync($"{baseUrl}/train", null);

            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            return (false, await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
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

    private async Task<string> GetAiBaseUrlAsync()
    {
        var settings = await _context.SystemSettings.FirstAsync();
        return settings.AiServiceBaseUrl.TrimEnd('/');
    }
}