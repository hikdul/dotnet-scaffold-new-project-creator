namespace __P__.Application.Exceptions;

/// <summary>Mediator misconfiguration (e.g. no handler registered). Mapped to HTTP 500.</summary>
public class MediatorException : Exception
{
    public MediatorException(string message)
        : base(message) { }
}
