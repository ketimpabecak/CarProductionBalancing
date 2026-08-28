namespace BalancingApi.Dtos;

public class PlanningResponseDto
{
    public int PlanningId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public string CandidateToken { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public int OriginalTotal { get; set; }
    public int BalancedTotal { get; set; }
    public List<SlotResultDto> Slots { get; set; } = new();
}

public class SlotResultDto
{
    public int SlotOrder { get; set; }
    public string SlotName { get; set; } = string.Empty;
    public int OriginalQuantity { get; set; }
    public int BalancedQuantity { get; set; }
    public bool IsActive { get; set; }
}

public class PlanningHistoryDto
{
    public int PlanningId { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public int TotalSlots { get; set; }
}