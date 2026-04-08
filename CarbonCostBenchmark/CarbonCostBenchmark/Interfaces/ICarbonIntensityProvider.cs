namespace CarbonCostBenchmark.Interfaces;

/// <summary>
/// Returns the grid carbon intensity in gCO2e/kWh.
/// The only implementation in this benchmark is <c>FixedGridIntensityProvider</c>,
/// which returns the constant from <c>CarbonConstants</c> without any network call.
/// </summary>
public interface ICarbonIntensityProvider
{
    Task<double> GetGridIntensityAsync(CancellationToken ct = default);
}
