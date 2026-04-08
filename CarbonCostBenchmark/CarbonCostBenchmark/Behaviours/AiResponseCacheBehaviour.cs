using CarbonCostBenchmark.Interfaces;
using CarbonCostBenchmark.Models;
using TechnicalDogsbody.MicroMediator.Abstractions;
using ZiggyCreatures.Caching.Fusion;

namespace CarbonCostBenchmark.Behaviours;

/// <summary>
/// FusionCache exact-match cache keyed on <see cref="PageRenderRequest.CacheKey"/> (PageId).
/// Cache hits short-circuit the rest of the pipeline — no provider call, zero energy cost.
/// TTL: 1 hour.
/// Registered as an open generic so MicroMediator can resolve it for any request type;
/// only acts on requests that implement <see cref="ICacheable"/>.
/// </summary>
public sealed class AiResponseCacheBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private static readonly FusionCacheEntryOptions CacheOptions =
        new() { Duration = TimeSpan.FromHours(1) };

    private readonly IFusionCache _cache;

    public AiResponseCacheBehaviour(IFusionCache cache)
    {
        _cache = cache;
    }

    public async ValueTask<TResponse> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not (ICacheable cacheable and PageRenderRequest pageRequest))
            return await next();

        // Explicit TryGet so we can detect hit vs miss and set CacheHit correctly.
        var cached = await _cache.TryGetAsync<TResponse>(
            cacheable.CacheKey, token: cancellationToken);

        if (cached.HasValue)
        {
            // Return a new response marked as a cache hit with zero energy cost.
            var hit = new PageRenderResponse
            {
                RequestId = pageRequest.RequestId,
                PageId = pageRequest.PageId,
                TaskType = pageRequest.TaskType,
                ModelTier = ModelTier.None,
                CacheHit = true,
                TokensConsumed = 0,
                CarbonGco2e = 0,
                SimulatedLatencyMs = 0
            };
            return (TResponse)(object)hit;
        }

        // Cache miss — call next in the pipeline (handler + inner behaviours).
        var fresh = await next();

        // Store for subsequent requests to the same PageId.
        await _cache.SetAsync(cacheable.CacheKey, fresh, CacheOptions, cancellationToken);

        return fresh;
    }
}
