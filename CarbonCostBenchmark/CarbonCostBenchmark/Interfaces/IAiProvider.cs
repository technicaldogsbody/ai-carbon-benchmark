using CarbonCostBenchmark.Models;

namespace CarbonCostBenchmark.Interfaces;

/// <summary>
/// Abstraction for the AI inference provider.
/// In this benchmark the only implementation is <c>MockAiProvider</c>.
/// No live API calls are made.
/// </summary>
public interface IAiProvider
{
    Task<PageRenderResponse> GetSummaryAsync(IAiRequest request, CancellationToken ct = default);
}
