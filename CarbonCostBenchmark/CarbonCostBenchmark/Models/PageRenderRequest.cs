using CarbonCostBenchmark.Interfaces;
using TechnicalDogsbody.MicroMediator.Abstractions;

namespace CarbonCostBenchmark.Models;

/// <summary>
/// Represents a single CMS page render request in the benchmark workload.
/// Implements <see cref="IAiRequest"/> so pipeline behaviours can read/mutate
/// token limits and model tier, and <see cref="ICacheable"/> so
/// <c>AiResponseCacheBehaviour</c> can key the cache by page ID.
/// </summary>
public class PageRenderRequest : IRequest<PageRenderResponse>, IAiRequest, ICacheable
{
    public int RequestId { get; init; }
    public string PageId { get; init; } = string.Empty;
    public AiTaskType TaskType { get; init; }

    // IAiRequest — mutated by pipeline behaviours before the handler runs
    public int MaxTokens { get; set; }
    public ModelTier ModelTier { get; set; }

    // ICacheable — keyed on PageId for exact-match cache lookup
    public string CacheKey => PageId;
}
