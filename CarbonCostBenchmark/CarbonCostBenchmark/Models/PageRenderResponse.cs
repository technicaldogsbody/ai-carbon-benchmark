namespace CarbonCostBenchmark.Models;

/// <summary>
/// Result of processing a single <see cref="PageRenderRequest"/>.
/// Populated by <c>PageSummaryHandler</c> and enriched by
/// <c>CarbonMeasurementBehaviour</c> and <c>AiResponseCacheBehaviour</c>.
/// </summary>
public class PageRenderResponse
{
    public int RequestId { get; set; }
    public string PageId { get; set; } = string.Empty;
    public AiTaskType TaskType { get; set; }
    public ModelTier ModelTier { get; set; }
    public bool CacheHit { get; set; }
    public int TokensConsumed { get; set; }
    public double CarbonGco2e { get; set; }
    public long SimulatedLatencyMs { get; set; }
}
