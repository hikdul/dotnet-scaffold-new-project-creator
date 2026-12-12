using FluentValidation.Results;

namespace __P__.Application.Exceptions;

/// <summary>Input validation failed. Mapped to HTTP 400 (ValidationProblemDetails).</summary>
public class AppValidationException : Exception
{
    public List<string> ValidationErrors { get; } = [];

    public AppValidationException(string errorMessage)
        : base(errorMessage)
    {
        ValidationErrors.Add(errorMessage);
    }

    public AppValidationException(IEnumerable<string> errorMessages)
        : base("One or more validation errors occurred.")
    {
        ValidationErrors.AddRange(errorMessages);
    }

    public AppValidationException(ValidationResult validationResult)
        : base(validationResult.ToString())
    {
        ValidationErrors.AddRange(validationResult.Errors.Select(e => e.ErrorMessage));
    }
}
