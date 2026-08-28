using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BalancingApi.Models;

public class PlanningSlot
{
    [Key]
    public int PlanningSlotId { get; set; }

    public int PlanningId { get; set; }
    [ForeignKey(nameof(PlanningId))]
    public Planning Planning { get; set; } = null!;

    [Required]
    public int SlotOrder { get; set; }

    [Required]
    [MaxLength(50)]
    public string SlotName { get; set; } = string.Empty;

    [Required]
    public int OriginalQuantity { get; set; }

    [Required]
    public int BalancedQuantity { get; set; }

    [Required]
    public bool IsActive { get; set; }
}