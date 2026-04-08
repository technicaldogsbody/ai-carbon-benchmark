using CarbonCostBenchmark.Models;
using TechnicalDogsbody.MicroMediator.Abstractions;

namespace CarbonCostBenchmark.Behaviours;

/// <summary>
/// Routes each request to the appropriate model tier based on task type.
/// Summarisation → Small; ComplexReasoning → Large.
/// Registered as an open generic so MicroMediator can resolve it for any request type;
/// only acts on <see cref="PageRenderRequest"/>.
/// </summary>
public sealed class ModelRoutingBehaviour<TRequest, TResponse>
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
            pageRequest.ModelTier = pageRequest.TaskType == AiTaskType.ComplexReasoning
                ? ModelTier.Large
                : ModelTier.Small;
        }
        return await next();
    }
}
