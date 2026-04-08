namespace CarbonCostBenchmark.Interfaces;

/// <summary>Provides a stable cache key used by <c>AiResponseCacheBehaviour</c>.</summary>
public interface ICacheable
{
    string CacheKey { get; }
}
