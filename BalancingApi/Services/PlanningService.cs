using BalancingApi.Data;
using BalancingApi.Dtos;
using BalancingApi.Models;
using CarProductionBalancing.Exceptions;
using CarProductionBalancing;
using Microsoft.EntityFrameworkCore;

namespace BalancingApi.Services;

public class PlanningService : IPlanningService
{
    private readonly AppDbContext _db;
    private readonly IBalancingAlgorithm _balancer;

    public PlanningService(AppDbContext db, IBalancingAlgorithm balancer)
    {
        _db = db;
        _balancer = balancer;
    }

    public async Task<PlanningResponseDto> ProcessPlanningAsync(CreatePlanningRequest request)
    {
        var existingPlanning = await _db.Plannings
            .Include(p => p.Slots)
            .FirstOrDefaultAsync(p => p.RequestCode == request.RequestCode);

        if (existingPlanning != null)
        {
            return MapToResponse(existingPlanning, "IDEMPOTENT_RESPONSE");
        }

        try
        {
            int[] originalPlan = request.Slots.OrderBy(s => s.SlotOrder).Select(s => s.OriginalQuantity).ToArray();

            int[] balancedPlan = _balancer.Balance(originalPlan);

            var newPlanning = new Planning
            {
                RequestCode = request.RequestCode,
                CandidateToken = request.CandidateToken,
                Status = "SUCCESS"
            };

            for (int i = 0; i < request.Slots.Count; i++)
            {
                var slotReq = request.Slots[i];
                newPlanning.Slots.Add(new PlanningSlot
                {
                    SlotOrder = slotReq.SlotOrder,
                    SlotName = slotReq.SlotName,
                    OriginalQuantity = slotReq.OriginalQuantity,
                    BalancedQuantity = balancedPlan[i],
                    IsActive = slotReq.OriginalQuantity > 0
                });
            }

            _db.Plannings.Add(newPlanning);
            await _db.SaveChangesAsync();

            return MapToResponse(newPlanning, "CREATED");
        }
        catch (InvalidPlanningException ex)
        {
            throw new BadHttpRequestException($"Validasi Gagal: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new BadHttpRequestException($"Terjadi kesalahan sistem: {ex.Message}");
        }
    }

    public async Task<List<PlanningHistoryDto>> GetHistoryAsync()
    {
        return await _db.Plannings
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PlanningHistoryDto
            {
                PlanningId = p.PlanningId,
                RequestCode = p.RequestCode,
                CreatedAt = p.CreatedAt,
                Status = p.Status,
                TotalSlots = p.Slots.Count(s => s.IsActive)
            })
            .Take(50)
            .ToListAsync();
    }

    public async Task<PlanningResponseDto?> GetDetailAsync(int planningId)
    {
        var planning = await _db.Plannings
            .Include(p => p.Slots)
            .FirstOrDefaultAsync(p => p.PlanningId == planningId);

        return planning == null ? null : MapToResponse(planning, "EXISTS");
    }

    private PlanningResponseDto MapToResponse(Planning planning, string statusContext)
    {
        return new PlanningResponseDto
        {
            PlanningId = planning.PlanningId,
            RequestCode = planning.RequestCode,
            CandidateToken = planning.CandidateToken,
            CreatedAt = planning.CreatedAt,
            Status = statusContext,
            OriginalTotal = planning.Slots.Sum(s => s.OriginalQuantity),
            BalancedTotal = planning.Slots.Sum(s => s.BalancedQuantity),
            Slots = planning.Slots.OrderBy(s => s.SlotOrder).Select(s => new SlotResultDto
            {
                SlotOrder = s.SlotOrder,
                SlotName = s.SlotName,
                OriginalQuantity = s.OriginalQuantity,
                BalancedQuantity = s.BalancedQuantity,
                IsActive = s.IsActive
            }).ToList()
        };
    }
}