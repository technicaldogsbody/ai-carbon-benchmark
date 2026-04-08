using CarbonCostBenchmark.Constants;
using CarbonCostBenchmark.Interfaces;

namespace CarbonCostBenchmark.Mock;

/// <summary>
/// Returns the fixed UK grid carbon intensity constant from <see cref="CarbonConstants"/>.
/// No network call is made. This mock satisfies the <see cref="ICarbonIntensityProvider"/>
/// interface so <c>CarbonMeasurementBehaviour</c> receives the value through DI.
/// </summary>
public sealed class FixedGridIntensityProvider : ICarbonIntensityProvider
{
    public Task<double> GetGridIntensityAsync(CancellationToken ct = default) =>
        Task.FromResult(CarbonConstants.GridIntensityGco2ePerKwh);
}
