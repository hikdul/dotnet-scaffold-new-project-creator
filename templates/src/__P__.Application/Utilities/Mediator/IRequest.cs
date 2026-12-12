namespace __P__.Application.Utilities.Mediator;

/// <summary>A command or query that returns <typeparamref name="TResponse"/>.</summary>
public interface IRequest<TResponse> { }

/// <summary>A command that returns nothing.</summary>
public interface IRequest { }
