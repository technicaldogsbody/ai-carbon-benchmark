using CarbonCostBenchmark.Interfaces;
using CarbonCostBenchmark.Models;

namespace CarbonCostBenchmark.Runners;

/// <summary>
/// Option A — unoptimised baseline.
/// Calls <see cref="IAiProvider"/> directly for every request.
/// No caching, no task routing, no MicroMediator pipeline.
/// Every request uses the large model with a 500-token response.
/// </summary>
public sealed class OptionARunner
{
    private readonly IAiProvider _provider;

    public OptionARunner(IAiProvider provider)
    {
        _provider = provider;
    }

    public async Task<BenchmarkResult> RunAsync(
        IReadOnlyList<PageRenderRequest> workload,
        CancellationToken ct = default)
    {
        var result = new BenchmarkResult { Label = "Option A", TotalRequests = workload.Count };

        foreach (var request in workload)
        {
            // No routing: always large model, no token cap enforced by a pipeline
            request.ModelTier = ModelTier.Large;
            request.MaxTokens = 500;

            var response = await _provider.GetSummaryAsync(request, ct);

            result.ProviderCallsMade++;
            result.TotalTokens += response.TokensConsumed;
            result.TotalSimulatedMs += response.SimulatedLatencyMs;
        }

        return result;
    }
}
