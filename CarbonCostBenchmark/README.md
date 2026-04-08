# Carbon Cost Benchmark

A .NET 10 console application demonstrating the carbon cost difference between two AI inference architectures applied to a CMS page-rendering scenario. Built as the contrasting pair case study for the white paper *The Carbon Cost of Intelligence: Architecting AI in Enterprise Web Applications*.

<!-- TODO: link to published white paper at technicaldogsbody.com -->

## Quick start

```bash
cd CarbonCostBenchmark
dotnet run --project CarbonCostBenchmark
```

No API keys, environment variables, or network access required. Expected run time: under 120 seconds.

## What it does

The benchmark generates a fixed workload of 1,000 simulated CMS page-render requests, then runs the same workload through two architectural approaches:

| | Option A | Option B |
|---|---|---|
| Model | Single large model for all requests | Small model for summaries, large for complex tasks |
| Caching | None | FusionCache with 1-hour TTL |
| Routing | None | MicroMediator pipeline with 4 behaviours |
| Carbon measurement | None | CarbonMeasurementBehaviour |

## Workload distribution

| Segment | Count | Page pool | Task type |
|---------|-------|-----------|-----------|
| Cache-eligible | 600 | PAGE-001…PAGE-100 (100 IDs, pre-warmed) | Summarisation |
| New summarisation | 300 | PAGE-101…PAGE-400 (unique) | Summarisation |
| New complex | 100 | PAGE-401…PAGE-500 (unique) | ComplexReasoning |

The workload is built with `new Random(42)` so every run produces identical output.

## Carbon calculation

All arithmetic uses the SCI-aligned formula, implemented once in `Constants/CarbonConstants.cs`:

```
energy_kWh   = (tokens / 1,000) × 0.0003
carbon_gCO2e = energy_kWh × 233
```

| Constant | Value | Source |
|----------|-------|--------|
| Grid intensity | 233 gCO2e/kWh | National Grid ESO, UK average 2025 |
| Energy per 1,000 tokens | 0.0003 kWh | Conservative approximation (white paper) |

## Expected output

```
Grid intensity   : 233 gCO2e/kWh (National Grid ESO, UK average 2025)
Energy per token : 0.0003 kWh per 1,000 tokens (conservative approximation)
Workload         : 1,000 requests (600 cache-eligible, 300 summarisation, 100 complex)

┌───────────────────────┬──────────────┬──────────────┬────────┐
│ Metric                │   Option A   │   Option B   │ Saving │
├───────────────────────┼──────────────┼──────────────┼────────┤
│ Total requests        │        1,000 │        1,000 │        │
│ Provider calls made   │        1,000 │          400 │  60.0% │
│ Cache hit rate        │           0% │          60% │        │
│ Tokens consumed       │      500,000 │       70,000 │  86.0% │
│ Estimated energy (Wh) │     150.0 Wh │      21.0 Wh │  86.0% │
│ Estimated carbon      │     34.95 g  │       4.89 g │  86.0% │
│ Simulated duration    │  ~50,000 ms  │  ~20,000 ms  │  60.0% │
└───────────────────────┴──────────────┴──────────────┴────────┘
```

Followed by a mixed sample of 10 Option B requests (4 cache hits, 3 summarisation cache misses, 3 complex reasoning cache misses), showing all three pipeline outcomes in a single table:

```
┌─────┬──────────┬───────────┬────────────┬──────┬────────┬────────────────┐
│   # │ PageId   │ Task Type │ Model Used │ Hit? │ Tokens │ Carbon (gCO2e) │
├─────┼──────────┼───────────┼────────────┼──────┼────────┼────────────────┤
│   1 │ PAGE-067 │ Summary   │ —          │  ✓   │      0 │         0.0000 │
│   2 │ PAGE-015 │ Summary   │ —          │  ✓   │      0 │         0.0000 │
│   3 │ PAGE-013 │ Summary   │ —          │  ✓   │      0 │         0.0000 │
│   4 │ PAGE-053 │ Summary   │ —          │  ✓   │      0 │         0.0000 │
│ 601 │ PAGE-101 │ Summary   │ Small      │  ✗   │    100 │         0.0070 │
│ 602 │ PAGE-102 │ Summary   │ Small      │  ✗   │    100 │         0.0070 │
│ 603 │ PAGE-103 │ Summary   │ Small      │  ✗   │    100 │         0.0070 │
│ 901 │ PAGE-401 │ Complex   │ Large      │  ✗   │    400 │         0.0280 │
│ 902 │ PAGE-402 │ Complex   │ Large      │  ✗   │    400 │         0.0280 │
│ 903 │ PAGE-403 │ Complex   │ Large      │  ✗   │    400 │         0.0280 │
└─────┴──────────┴───────────┴────────────┴──────┴────────┴────────────────┘
```

## Project structure

```
CarbonCostBenchmark/
├── Constants/CarbonConstants.cs          — single source of truth for emission factors
├── Models/                               — request, response, result, enums
├── Interfaces/                           — IAiProvider, ICacheable, IAiRequest, ICarbonIntensityProvider
├── Mock/                                 — MockAiProvider (50 ms delay), FixedGridIntensityProvider
├── Behaviours/                           — MicroMediator pipeline (Option B only)
│   ├── OutputLengthEnforcementBehaviour  — sets MaxTokens per task type
│   ├── ModelRoutingBehaviour             — selects Small/Large model tier
│   ├── AiResponseCacheBehaviour          — FusionCache TryGet/Set, 1-hour TTL
│   └── CarbonMeasurementBehaviour        — computes carbon post-response
├── Handlers/PageSummaryHandler.cs        — MicroMediator handler → IAiProvider
├── Runners/
│   ├── OptionARunner.cs                  — direct provider loop, no pipeline
│   └── OptionBRunner.cs                  — sends via IMediator
├── Output/ResultsPrinter.cs              — Spectre.Console rendering
└── Program.cs                            — DI wiring, workload generation, orchestration
```

## Design principles

- No external API calls — `MockAiProvider` simulates AI responses deterministically.
- All carbon arithmetic in `CarbonConstants` only — no inline numbers in feature code.
- MicroMediator pipeline wired entirely through `IServiceCollection`.
- FusionCache in-memory only — no Redis, no distributed back-plane.
- `new Random(42)` registered as DI singleton.
- All output via Spectre.Console — no `Console.Write*` in feature code.

## Licence

MIT. This repository is a benchmark demonstrating concepts from the white paper, not a maintained library. Issues and pull requests are not expected.
