namespace __P__.Application.Utilities.Mediator;

/// <summary>
/// Sends commands/queries to their handler. In-house replacement for MediatR:
/// never add the MediatR package.
/// </summary>
public interface IMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request);
    Task Send(IRequest request);
}
