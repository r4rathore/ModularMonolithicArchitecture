using MediatR;

namespace BuildingBlocks;

public interface IIdempotentCommand
{
    Guid RequestId { get; }
}

public interface IIdempotencyStore
{
    Task<bool> ExistsAsync(Guid requestId, CancellationToken cancellationToken);
    Task SaveAsync(Guid requestId, CancellationToken cancellationToken);
}

public sealed class IdempotencyBehavior<TRequest, TResponse>(IIdempotencyStore store)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not IIdempotentCommand idempotentRequest)
        {
            return await next();
        }

        if (await store.ExistsAsync(idempotentRequest.RequestId, cancellationToken))
        {
            throw new InvalidOperationException($"Duplicate request: {idempotentRequest.RequestId}");
        }

        var response = await next();
        await store.SaveAsync(idempotentRequest.RequestId, cancellationToken);
        return response;
    }
}
