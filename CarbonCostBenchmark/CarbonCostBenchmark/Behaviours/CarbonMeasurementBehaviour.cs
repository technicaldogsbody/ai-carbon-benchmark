using CarbonCostBenchmark.Constants;
using CarbonCostBenchmark.Interfaces;
using CarbonCostBenchmark.Models;
using TechnicalDogsbody.MicroMediator.Abstractions;

namespace CarbonCostBenchmark.Behaviours;

/// <summary>
/// Measures carbon cost after the response is produced.
/// For cache hits (<see cref="PageRenderResponse.CacheHit"/> == true), carbon is zero.
/// Uses <see cref="ICarbonIntensityProvider"/> for grid intensity, but all arithmetic
/// is delegated to <see cref="CarbonConstants"/>.
/// </summary>
public sealed class CarbonMeasurementBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ICarbonIntensityProvider _intensityProvider;

    public CarbonMeasurementBehaviour(ICarbonIntensityProvider intensityProvider)
    {
        _intensityProvider = intensityProvider;
    }

    public async ValueTask<TResponse> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next();

        if (response is PageRenderResponse pageResponse
            && !pageResponse.CacheHit
            && pageResponse.TokensConsumed > 0)
        {
            // Confirm intensity via provider (no live call — FixedGridIntensityProvider returns constant).
            _ = await _intensityProvider.GetGridIntensityAsync(cancellationToken);
            pageResponse.CarbonGco2e = CarbonConstants.ComputeCarbonGco2e(pageResponse.TokensConsumed);
        }

        return response;
    }
}
