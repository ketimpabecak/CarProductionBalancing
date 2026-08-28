using BalancingApi.Dtos;
using BalancingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BalancingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanningsController : ControllerBase
{
    private readonly IPlanningService _planningService;

    public PlanningsController(IPlanningService planningService)
    {
        _planningService = planningService;
    }

    // POST /api/plannings
    [HttpPost]
    public async Task<IActionResult> CreatePlanning([FromBody] CreatePlanningRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); // Menampilkan error field yang bermasalah
        }

        try
        {
            var result = await _planningService.ProcessPlanningAsync(request);

            // Jika idempotent, bisa return 200 OK. Jika baru, 201 Created.
            int statusCode = result.Status == "IDEMPOTENT_RESPONSE" ? 200 : 201;
            return StatusCode(statusCode, result);
        }
        catch (BadHttpRequestException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET /api/plannings
    [HttpGet]
    public async Task<IActionResult> GetHistory()
    {
        var history = await _planningService.GetHistoryAsync();
        return Ok(history);
    }

    // GET /api/plannings/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var detail = await _planningService.GetDetailAsync(id);
        if (detail == null) return NotFound(new { error = "Planning tidak ditemukan." });

        return Ok(detail);
    }
}