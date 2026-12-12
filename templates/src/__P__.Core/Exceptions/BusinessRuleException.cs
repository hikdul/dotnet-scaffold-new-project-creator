namespace __P__.Core.Exceptions;

/// <summary>
/// Thrown when a domain business rule is violated. Mapped to HTTP 400.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message) { }
}
