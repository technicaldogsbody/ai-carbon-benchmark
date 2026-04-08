namespace CarbonCostBenchmark.Models;

/// <summary>Identifies which AI model tier was used to serve a request.</summary>
public enum ModelTier
{
    /// <summary>No model was used — the response was served from cache.</summary>
    None,

    /// <summary>GPT-4o-mini equivalent. Default output: 100 tokens.</summary>
    Small,

    /// <summary>GPT-4o equivalent. Default output: 500 tokens; capped at 400 by Option B pipeline.</summary>
    Large
}
