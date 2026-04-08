using CarbonCostBenchmark.Interfaces;
using CarbonCostBenchmark.Models;
using TechnicalDogsbody.MicroMediator.Abstractions;

namespace CarbonCostBenchmark.Handlers;

/// <summary>
/// MicroMediator request handler for <see cref="PageRenderRequest"/>.
/// Delegates to <see cref="IAiProvider"/> — all pipeline behaviours
/// (routing, caching, carbon measurement) run before/after this handler.
/// </summary>
public sealed class PageSummaryHandler : IRequestHandler<PageRenderRequest, PageRenderResponse>
{
    private readonly IAiProvider _provider;

    public PageSummaryHandler(IAiProvider provider)
    {
        _provider = provider;
    }

    public async ValueTask<PageRenderResponse> HandleAsync(
        PageRenderRequest request,
        CancellationToken cancellationToken)
    {
        return await _provider.GetSummaryAsync(request, cancellationToken);
    }
}
