using System.ComponentModel.DataAnnotations;

namespace BalancingApi.Dtos;

public class CreatePlanningRequest
{
    [Required(ErrorMessage = "RequestCode wajib diisi.")]
    [MaxLength(100)]
    public string RequestCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "CandidateToken wajib diisi.")]
    public string CandidateToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "Slots wajib diisi.")]
    [MinLength(1, ErrorMessage = "Minimal harus ada 1 slot.")]
    public List<SlotDto> Slots { get; set; } = new();
}

public class SlotDto
{
    [Required]
    public int SlotOrder { get; set; }

    [Required]
    [MaxLength(50)]
    public string SlotName { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Quantity tidak boleh negatif.")]
    public int OriginalQuantity { get; set; }
}