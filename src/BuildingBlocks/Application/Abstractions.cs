namespace BuildingBlocks.Application;

public interface ICommand<out TResponse> { }

public interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    Task<TResponse> Handle(TCommand command, CancellationToken cancellationToken);
}

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default);
    Task SubscribeAsync<TEvent>(Func<TEvent, CancellationToken, Task> handler);
}
