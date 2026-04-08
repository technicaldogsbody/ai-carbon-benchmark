using CarbonCostBenchmark.Models;

namespace CarbonCostBenchmark.Interfaces;

/// <summary>
/// Exposes the token-limit and model-tier properties used by the MicroMediator
/// pipeline behaviours (OutputLengthEnforcement, ModelRouting).
/// </summary>
public interface IAiRequest
{
    int MaxTokens { get; set; }
    ModelTier ModelTier { get; set; }
}
