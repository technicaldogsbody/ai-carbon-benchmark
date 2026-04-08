using CarbonCostBenchmark.Constants;

namespace CarbonCostBenchmark.Models;

/// <summary>
/// Aggregated figures for a single option run (Option A or Option B).
/// Carbon and energy figures are computed via <see cref="CarbonConstants"/>
/// — no inline arithmetic here.
/// </summary>
public class BenchmarkResult
{
    public string Label { get; init; } = string.Empty;
    public int TotalRequests { get; set; }
    public int ProviderCallsMade { get; set; }
    public int CacheHits { get; set; }
    public long TotalTokens { get; set; }
    public long TotalSimulatedMs { get; set; }

    /// <summary>First 10 responses — populated for Option B only.</summary>
    public IReadOnlyList<PageRenderResponse> PerRequestDetail { get; init; } =
        Array.Empty<PageRenderResponse>();

    public double CacheHitRate =>
        TotalRequests == 0 ? 0 : (double)CacheHits / TotalRequests;

    /// <summary>Total energy in watt-hours, delegated to <see cref="CarbonConstants"/>.</summary>
    public double TotalEnergyWh => CarbonConstants.ComputeEnergyWh(TotalTokens);

    /// <summary>Total carbon in gCO2e, delegated to <see cref="CarbonConstants"/>.</summary>
    public double TotalCarbonGco2e => CarbonConstants.ComputeCarbonGco2e(TotalTokens);
}
