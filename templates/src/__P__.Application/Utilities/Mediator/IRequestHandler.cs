namespace __P__.Application.Utilities.Mediator;

/// <summary>Handles <typeparamref name="TRequest"/>. Auto-registered (Scrutor) when public.</summary>
public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request);
}

/// <summary>Handles a request without a response. Auto-registered (Scrutor) when public.</summary>
public interface IRequestHandler<TRequest>
    where TRequest : IRequest
{
    Task Handle(TRequest request);
}
