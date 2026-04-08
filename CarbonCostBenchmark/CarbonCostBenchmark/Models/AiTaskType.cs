namespace CarbonCostBenchmark.Models;

/// <summary>Classifies the type of AI task required for a page render request.</summary>
public enum AiTaskType
{
    /// <summary>Short content summary — routed to the small model tier in Option B.</summary>
    Summarisation,

    /// <summary>Longer structured analysis — routed to the large model tier in Option B.</summary>
    ComplexReasoning
}
