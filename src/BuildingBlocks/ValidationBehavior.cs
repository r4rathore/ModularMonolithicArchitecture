using MediatR;

namespace BuildingBlocks;

public interface IRequestValidator<in TRequest>
{
    IReadOnlyCollection<string> Validate(TRequest request);
}

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IRequestValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var errors = validators.SelectMany(v => v.Validate(request)).Where(e => !string.IsNullOrWhiteSpace(e)).ToArray();
        if (errors.Length > 0)
        {
            throw new InvalidOperationException(string.Join("; ", errors));
        }

        return next();
    }
}
