using CarbonCostBenchmark.Models;
using TechnicalDogsbody.MicroMediator.Abstractions;

namespace CarbonCostBenchmark.Behaviours;

/// <summary>
/// Sets <see cref="PageRenderRequest.MaxTokens"/> based on task type before the
/// request proceeds further down the pipeline.
/// Summarisation → 100 tokens; ComplexReasoning → 400 tokens.
/// Registered as an open generic so MicroMediator can resolve it for any request type;
/// only acts on <see cref="PageRenderRequest"/>.
/// </summary>
public sealed class OutputLengthEnforcementBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async ValueTask<TResponse> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is PageRenderRequest pageRequest)
        {
            pageRequest.MaxTokens = pageRequest.TaskType == AiTaskType.ComplexReasoning ? 400 : 100;
        }
        return await next();
    }
}
