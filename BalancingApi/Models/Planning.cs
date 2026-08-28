using System.ComponentModel.DataAnnotations;

namespace BalancingApi.Models;

public class Planning
{
    [Key]
    public int PlanningId { get; set; }

    [Required]
    [MaxLength(100)]
    public string RequestCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string CandidateToken { get; set; } = "VEH-Jerry_Code";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "SUCCESS";

    // Navigation property
    public ICollection<PlanningSlot> Slots { get; set; } = new List<PlanningSlot>();
}