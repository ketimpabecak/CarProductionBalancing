using System;
using System.Net.Http.Json;
using BalancingApi.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BalancingApi.IntegrationTests;

public class PlanningApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PlanningApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreatePlanning_ValidRequest_ReturnsSuccessAndBalancedData()
    {
        var uniqueRequestCode = $"TEST-REQ-{Guid.NewGuid().ToString()}";

        var request = new CreatePlanningRequest
        {
            RequestCode = uniqueRequestCode,
            CandidateToken = "VEH-JERRY_CODE",
            Slots = new List<SlotDto>
            {
                new() { SlotOrder = 1, SlotName = "Senin", OriginalQuantity = 4 },
                new() { SlotOrder = 2, SlotName = "Selasa", OriginalQuantity = 5 },
                new() { SlotOrder = 3, SlotName = "Rabu", OriginalQuantity = 1 },
                new() { SlotOrder = 4, SlotName = "Kamis", OriginalQuantity = 7 },
                new() { SlotOrder = 5, SlotName = "Jumat", OriginalQuantity = 6 },
                new() { SlotOrder = 6, SlotName = "Sabtu", OriginalQuantity = 4 },
                new() { SlotOrder = 7, SlotName = "Minggu", OriginalQuantity = 0 }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/plannings", request);
        var result = await response.Content.ReadFromJsonAsync<PlanningResponseDto>();

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(201, (int)response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(27, result.OriginalTotal);
        Assert.Equal(27, result.BalancedTotal);
        Assert.Equal(
            0,
            result.Slots.First(s => s.SlotName == "Minggu").BalancedQuantity
        );
    }

    [Fact]
    public async Task CreatePlanning_SameRequestCode_ReturnsIdempotentResponse()
    {
        var idempotentRequestCode = $"IDEMPOTENT-TEST-{Guid.NewGuid().ToString()}";

        var request = new CreatePlanningRequest
        {
            RequestCode = idempotentRequestCode,
            CandidateToken = "VEH-JERRY_CODE",
            Slots = new List<SlotDto>
            {
                new()
                {
                    SlotOrder = 1,
                    SlotName = "Senin",
                    OriginalQuantity = 10
                }
            }
        };

        var response1 =
            await _client.PostAsJsonAsync("/api/plannings", request);
        Assert.Equal(201, (int)response1.StatusCode);

        var response2 =
            await _client.PostAsJsonAsync("/api/plannings", request);

        var result2 =
            await response2.Content.ReadFromJsonAsync<PlanningResponseDto>();

        Assert.True(response1.IsSuccessStatusCode);
        Assert.True(response2.IsSuccessStatusCode);
        Assert.Equal(200, (int)response2.StatusCode);
        Assert.Equal("IDEMPOTENT_RESPONSE", result2!.Status);
    }
}