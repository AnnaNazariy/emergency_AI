using EmergencyDispatchSystem.ViewModels;

namespace EmergencyDispatchSystem.Services;

public interface IDispatchRecommendationService
{
    Task<DispatchRecommendationViewModel> BuildRecommendationAsync(int incidentId);

    Task<(bool Success, string? Error, int? AssignmentId)> CreateAssignmentFromRecommendationAsync(
        int incidentId,
        int emergencyUnitId,
        int vehicleId,
        int crewId,
        string? dispatcherComment);
}