namespace __P__.Application.Exceptions;

/// <summary>The requested resource does not exist. Mapped to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message) { }

    public NotFoundException(string entityName, object key)
        : base($"{entityName} '{key}' was not found.") { }
}
