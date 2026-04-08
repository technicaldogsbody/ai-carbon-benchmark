using CarbonCostBenchmark.Constants;
using CarbonCostBenchmark.Interfaces;
using CarbonCostBenchmark.Models;

namespace CarbonCostBenchmark.Mock;

/// <summary>
/// Deterministic AI provider mock. No network I/O, no HttpClient.
/// Token counts are fixed by model tier and capped by <see cref="IAiRequest.MaxTokens"/>.
/// Simulates 50 ms latency per call so timing output is meaningful.
/// </summary>
public sealed class MockAiProvider : IAiProvider
{
    private const int SmallModelTokens = 100;
    private const int LargeModelTokens = 500;
    private const int SimulatedDelayMs = 50;

    public async Task<PageRenderResponse> GetSummaryAsync(IAiRequest request, CancellationToken ct = default)
    {
        await Task.Delay(SimulatedDelayMs, ct);

        int tierDefault = request.ModelTier == ModelTier.Small ? SmallModelTokens : LargeModelTokens;
        int tokens = Math.Min(request.MaxTokens > 0 ? request.MaxTokens : tierDefault, tierDefault);

        var pageRequest = (PageRenderRequest)request;

        return new PageRenderResponse
        {
            RequestId = pageRequest.RequestId,
            PageId = pageRequest.PageId,
            TaskType = pageRequest.TaskType,
            ModelTier = request.ModelTier,
            CacheHit = false,
            TokensConsumed = tokens,
            CarbonGco2e = CarbonConstants.ComputeCarbonGco2e(tokens),
            SimulatedLatencyMs = SimulatedDelayMs
        };
    }
}
