using CarbonCostBenchmark.Constants;
using CarbonCostBenchmark.Models;
using Spectre.Console;

namespace CarbonCostBenchmark.Output;

/// <summary>
/// Renders benchmark output using Spectre.Console.
/// No raw Console.Write* calls are used.
/// </summary>
public sealed class ResultsPrinter
{
    private const int TotalRequests = 1_000;
    private const int CacheEligibleCount = 600;
    private const int SummarisationCount = 300;
    private const int ComplexCount = 100;

    /// <summary>
    /// Prints the run configuration header: grid intensity, energy-per-token constant,
    /// and workload distribution. Both constants are read from <see cref="CarbonConstants"/>.
    /// </summary>
    public void PrintHeader()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold white]Carbon Cost Benchmark[/]").RuleStyle("grey50"));
        AnsiConsole.WriteLine();

        var grid = new Grid();
        grid.AddColumn(new GridColumn().Width(24));
        grid.AddColumn();

        grid.AddRow(
            "[grey]Grid intensity   :[/]",
            $"[yellow]{CarbonConstants.GridIntensityGco2ePerKwh:F0} gCO2e/kWh[/] [grey](National Grid ESO, UK average 2025)[/]");

        grid.AddRow(
            "[grey]Energy per token :[/]",
            $"[yellow]{CarbonConstants.EnergyPerThousandTokensKwh} kWh per 1,000 tokens[/] [grey](conservative approximation)[/]");

        grid.AddRow(
            "[grey]Workload         :[/]",
            $"[white]{TotalRequests:N0} requests[/] [grey]({CacheEligibleCount} cache-eligible, {SummarisationCount} summarisation, {ComplexCount} complex)[/]");

        AnsiConsole.Write(grid);
        AnsiConsole.WriteLine();
    }

    /// <summary>
    /// Prints the side-by-side comparison table.
    /// The saving column is computed at runtime and colour-coded:
    /// green &gt;50%, yellow 20–50%, red &lt;20%.
    /// </summary>
    public void PrintComparisonTable(BenchmarkResult optionA, BenchmarkResult optionB)
    {
        AnsiConsole.Write(new Rule("[bold white]Results Comparison[/]").RuleStyle("grey50"));
        AnsiConsole.WriteLine();

        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn(new TableColumn("[bold]Metric[/]"))
            .AddColumn(new TableColumn("[bold]Option A[/] [grey](unoptimised)[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Option B[/] [grey](optimised)[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Saving[/]").RightAligned());

        table.AddRow(
            "Total requests",
            $"{optionA.TotalRequests:N0}",
            $"{optionB.TotalRequests:N0}",
            "");

        table.AddRow(
            "Provider calls made",
            $"{optionA.ProviderCallsMade:N0}",
            $"{optionB.ProviderCallsMade:N0}",
            FormatSaving(optionA.ProviderCallsMade, optionB.ProviderCallsMade));

        table.AddRow(
            "Cache hit rate",
            $"{optionA.CacheHitRate:P0}",
            $"{optionB.CacheHitRate:P0}",
            "");

        table.AddRow(
            "Tokens consumed",
            $"{optionA.TotalTokens:N0}",
            $"{optionB.TotalTokens:N0}",
            FormatSaving(optionA.TotalTokens, optionB.TotalTokens));

        table.AddRow(
            "Estimated energy (Wh)",
            $"{optionA.TotalEnergyWh:F1} Wh",
            $"{optionB.TotalEnergyWh:F1} Wh",
            FormatSaving(optionA.TotalEnergyWh, optionB.TotalEnergyWh));

        table.AddRow(
            "[bold]Estimated carbon (gCO2e)[/]",
            $"[bold]{optionA.TotalCarbonGco2e:F2} g[/]",
            $"[bold]{optionB.TotalCarbonGco2e:F2} g[/]",
            FormatSaving(optionA.TotalCarbonGco2e, optionB.TotalCarbonGco2e));

        table.AddRow(
            "Simulated duration (ms)",
            $"~{optionA.TotalSimulatedMs:N0} ms",
            $"~{optionB.TotalSimulatedMs:N0} ms",
            FormatSaving(optionA.TotalSimulatedMs, optionB.TotalSimulatedMs));

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    /// <summary>
    /// Prints a mixed sample of 4 cache hits, 3 summarisation misses, and 3 complex
    /// reasoning misses, making all three pipeline outcomes visible in one table:
    /// caching (zero tokens), small-model routing (100 tokens), large-model routing (400 tokens).
    /// </summary>
    public void PrintDetailTable(BenchmarkResult optionB)
    {
        AnsiConsole.Write(new Rule("[bold white]Option B — Sample Requests (4 cache hits, 3 summarisation, 3 complex)[/]").RuleStyle("grey50"));
        AnsiConsole.WriteLine();

        var hits = optionB.PerRequestDetail.Where(r => r.CacheHit).Take(4);
        var summaryMisses = optionB.PerRequestDetail.Where(r => !r.CacheHit && r.TaskType == AiTaskType.Summarisation).Take(3);
        var complexMisses = optionB.PerRequestDetail.Where(r => !r.CacheHit && r.TaskType == AiTaskType.ComplexReasoning).Take(3);
        var sample = hits.Concat(summaryMisses).Concat(complexMisses).OrderBy(r => r.RequestId).ToList();

        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn(new TableColumn("[bold]#[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]PageId[/]"))
            .AddColumn(new TableColumn("[bold]Task Type[/]"))
            .AddColumn(new TableColumn("[bold]Model Used[/]"))
            .AddColumn(new TableColumn("[bold]Hit?[/]").Centered())
            .AddColumn(new TableColumn("[bold]Tokens[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Carbon (gCO2e)[/]").RightAligned());

        foreach (var r in sample)
        {
            var style = r.CacheHit ? "grey" : "white";
            var cacheHitDisplay = r.CacheHit ? "[green]✓[/]" : "[red]✗[/]";
            var taskTypeDisplay = r.TaskType switch
            {
                AiTaskType.Summarisation => "Summary",
                AiTaskType.ComplexReasoning => "Complex",
                _ => r.TaskType.ToString()
            };
            var modelDisplay = r.ModelTier switch
            {
                ModelTier.Small => "[cyan]Small[/]",
                ModelTier.Large => "[yellow]Large[/]",
                _ => "[grey]—[/]"
            };

            table.AddRow(
                $"[{style}]{r.RequestId}[/]",
                $"[{style}]{r.PageId}[/]",
                $"[{style}]{taskTypeDisplay}[/]",
                modelDisplay,
                cacheHitDisplay,
                $"[{style}]{r.TokensConsumed:N0}[/]",
                $"[{style}]{r.CarbonGco2e:F4}[/]");
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    private static string FormatSaving(double a, double b)
    {
        if (a == 0) return "";
        double saving = (a - b) / a;
        string colour = saving > 0.50 ? "green" : saving >= 0.20 ? "yellow" : "red";
        return $"[{colour}]{saving:P1}[/]";
    }

    private static string FormatSaving(long a, long b) => FormatSaving((double)a, (double)b);
}
