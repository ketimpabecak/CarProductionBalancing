using BalancingApi.Dtos;

namespace BalancingApi.Services;

public interface IPlanningService
{
    Task<PlanningResponseDto> ProcessPlanningAsync(CreatePlanningRequest request);
    Task<List<PlanningHistoryDto>> GetHistoryAsync();
    Task<PlanningResponseDto?> GetDetailAsync(int planningId);
}