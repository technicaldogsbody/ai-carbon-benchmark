using CarbonCostBenchmark.Models;
using TechnicalDogsbody.MicroMediator.Abstractions;

namespace CarbonCostBenchmark.Runners;

/// <summary>
/// Option B — optimised pipeline.
/// Each request passes through the MicroMediator pipeline:
/// OutputLengthEnforcement → ModelRouting → AiResponseCache → CarbonMeasurement → PageSummaryHandler.
/// FusionCache serves 60% of requests from cache (zero energy cost).
/// </summary>
public sealed class OptionBRunner
{
    private readonly IMediator _mediator;

    public OptionBRunner(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<BenchmarkResult> RunAsync(
        IReadOnlyList<PageRenderRequest> workload,
        CancellationToken ct = default)
    {
        var detail = new List<PageRenderResponse>();
        var result = new BenchmarkResult
        {
            Label = "Option B",
            TotalRequests = workload.Count,
            PerRequestDetail = detail
        };

        foreach (var request in workload)
        {
            var response = await _mediator.SendAsync(request, ct);

            if (!response.CacheHit)
                result.ProviderCallsMade++;
            else
                result.CacheHits++;

            result.TotalTokens += response.TokensConsumed;
            result.TotalSimulatedMs += response.SimulatedLatencyMs;

            detail.Add(response);
        }

        return result;
    }
}
