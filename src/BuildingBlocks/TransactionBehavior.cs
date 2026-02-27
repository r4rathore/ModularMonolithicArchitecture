using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks;

public sealed class TransactionBehavior<TRequest, TResponse>(IEnumerable<DbContext> dbContexts)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var contexts = dbContexts.ToArray();
        if (contexts.Length == 0)
        {
            return await next();
        }

        await using var tx = await contexts[0].Database.BeginTransactionAsync(cancellationToken);
        var response = await next();

        foreach (var context in contexts)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        return response;
    }
}
