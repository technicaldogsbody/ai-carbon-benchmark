namespace CarbonCostBenchmark.Constants;

/// <summary>
/// Single source of truth for all carbon calculation constants and formulas.
/// No other file in this project may embed these numeric values inline.
/// </summary>
/// <remarks>
/// Grid intensity: National Grid ESO, UK average 2025.
/// Energy per token: conservative approximation documented in the white paper.
/// Formula: carbon_gCO2e = (tokens / 1000) * EnergyPerThousandTokensKwh * GridIntensityGco2ePerKwh
/// </remarks>
public static class CarbonConstants
{
    /// <summary>UK grid average carbon intensity: 233 gCO2e/kWh (National Grid ESO, 2025).</summary>
    public const double GridIntensityGco2ePerKwh = 233.0;

    /// <summary>Energy consumed per 1,000 tokens: 0.0003 kWh (conservative approximation).</summary>
    public const double EnergyPerThousandTokensKwh = 0.0003;

    /// <summary>Computes energy in kilowatt-hours for the given token count.</summary>
    public static double ComputeEnergyKwh(long tokens) =>
        tokens / 1_000.0 * EnergyPerThousandTokensKwh;

    /// <summary>Computes energy in watt-hours for the given token count (convenience for display).</summary>
    public static double ComputeEnergyWh(long tokens) =>
        ComputeEnergyKwh(tokens) * 1_000.0;

    /// <summary>Computes carbon emissions in gCO2e for the given token count.</summary>
    public static double ComputeCarbonGco2e(long tokens) =>
        ComputeEnergyKwh(tokens) * GridIntensityGco2ePerKwh;
}
