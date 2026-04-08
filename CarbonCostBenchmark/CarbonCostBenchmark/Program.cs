using CarbonCostBenchmark.Behaviours;
using CarbonCostBenchmark.Constants;
using CarbonCostBenchmark.Handlers;
using CarbonCostBenchmark.Interfaces;
using CarbonCostBenchmark.Mock;
using CarbonCostBenchmark.Models;
using CarbonCostBenchmark.Output;
using CarbonCostBenchmark.Runners;
using Microsoft.Extensions.DependencyInjection;
using TechnicalDogsbody.MicroMediator;
using ZiggyCreatures.Caching.Fusion;

// ── Workload generation ──────────────────────────────────────────────────────
// Seed = 42 for deterministic, reproducible output across all machines.
// Pool-A (600 requests): cache-eligible pages drawn randomly from PAGE-001…PAGE-100.
//   All 100 unique IDs are pre-warmed in the FusionCache before Option B runs,
//   so every pool-A request is a cache hit (zero provider calls, zero tokens).
// Pool-B (300 requests): unique sequential page IDs PAGE-101…PAGE-400 (no repeats).
// Pool-C (100 requests): unique sequential page IDs PAGE-401…PAGE-500 (no repeats).
// This gives Option B exactly 60% cache hit rate and 400 provider calls.
var rng = new Random(42);

static List<PageRenderRequest> BuildWorkload(Random random)
{
    var list = new List<PageRenderRequest>(1_000);

    // 600 cache-eligible requests from pool of 100 IDs (drawn with replacement)
    for (int i = 0; i < 600; i++)
    {
        int pageNum = random.Next(1, 101); // 1–100 inclusive
        list.Add(new PageRenderRequest
        {
            RequestId = list.Count + 1,
            PageId = $"PAGE-{pageNum:D3}",
            TaskType = AiTaskType.Summarisation
        });
    }

    // 300 brand-new summarisation pages — sequential, no repeats, no cache hits
    for (int i = 0; i < 300; i++)
    {
        list.Add(new PageRenderRequest
        {
            RequestId = list.Count + 1,
            PageId = $"PAGE-{101 + i:D3}",
            TaskType = AiTaskType.Summarisation
        });
    }

    // 100 brand-new complex reasoning pages — sequential, no repeats, no cache hits
    for (int i = 0; i < 100; i++)
    {
        list.Add(new PageRenderRequest
        {
            RequestId = list.Count + 1,
            PageId = $"PAGE-{401 + i:D3}",
            TaskType = AiTaskType.ComplexReasoning
        });
    }

    return list;
}

var workload = BuildWorkload(rng);

// ── Option A ─────────────────────────────────────────────────────────────────
// Fresh ServiceProvider. Direct provider calls, no cache, no pipeline.
var servicesA = new ServiceCollection();
servicesA.AddSingleton<IAiProvider, MockAiProvider>();
servicesA.AddSingleton<OptionARunner>();
await using var spA = servicesA.BuildServiceProvider();

var optionAResult = await spA.GetRequiredService<OptionARunner>()
    .RunAsync(workload);

// Option B uses a fresh workload built from the same seed so Option A's
// in-place mutations (ModelTier, MaxTokens) don't carry over.
var workloadB = BuildWorkload(new Random(42));

// ── Option B ─────────────────────────────────────────────────────────────────
// Fresh ServiceProvider with full MicroMediator pipeline + FusionCache.
// Pipeline behaviour registration order is REVERSE execution order in MicroMediator
// (last registered = innermost). Desired order:
//   OutputLengthEnforcement → ModelRouting → AiResponseCache → CarbonMeasurement → Handler
// So register: CarbonMeasurement first, AiResponseCache, ModelRouting, OutputLength last.
var servicesB = new ServiceCollection();
servicesB.AddMemoryCache();
servicesB.AddFusionCache();
servicesB.AddSingleton<IAiProvider, MockAiProvider>();
servicesB.AddSingleton<ICarbonIntensityProvider, FixedGridIntensityProvider>();
servicesB.AddMediator()
    .AddSingletonHandler<PageSummaryHandler>()
    .AddBehavior(typeof(CarbonMeasurementBehaviour<,>))       // innermost — runs last before handler
    .AddBehavior(typeof(AiResponseCacheBehaviour<,>))
    .AddBehavior(typeof(ModelRoutingBehaviour<,>))
    .AddBehavior(typeof(OutputLengthEnforcementBehaviour<,>)); // outermost — runs first

servicesB.AddSingleton<OptionBRunner>();
await using var spB = servicesB.BuildServiceProvider();

// Pre-warm the FusionCache with all 100 pool-A page IDs (PAGE-001…PAGE-100).
// Represents pages that have been previously cached from prior CMS activity —
// the real-world scenario described in the white paper. All 600 pool-A requests
// will be served from cache: zero tokens, zero provider calls.
var fusionCache = spB.GetRequiredService<IFusionCache>();
var warmUpOptions = new FusionCacheEntryOptions { Duration = TimeSpan.FromHours(1) };

for (int i = 1; i <= 100; i++)
{
    var pageId = $"PAGE-{i:D3}";
    var warmUpResponse = new PageRenderResponse
    {
        RequestId = 0,
        PageId = pageId,
        TaskType = AiTaskType.Summarisation,
        ModelTier = ModelTier.Small,
        CacheHit = false,
        TokensConsumed = 100,
        CarbonGco2e = CarbonConstants.ComputeCarbonGco2e(100),
        SimulatedLatencyMs = 50
    };
    await fusionCache.SetAsync(pageId, warmUpResponse, warmUpOptions);
}

var optionBResult = await spB.GetRequiredService<OptionBRunner>()
    .RunAsync(workloadB);

// ── Output ───────────────────────────────────────────────────────────────────
var printer = new ResultsPrinter();
printer.PrintHeader();
printer.PrintComparisonTable(optionAResult, optionBResult);
printer.PrintDetailTable(optionBResult);

