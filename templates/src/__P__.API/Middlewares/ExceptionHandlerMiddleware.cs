using System.Text.Json;
using __P__.Application.Exceptions;
using __P__.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace __P__.API.Middlewares;

/// <summary>Maps exceptions to RFC 7807 problem responses.</summary>
public class ExceptionHandlerMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly RequestDelegate next;
    private readonly ILogger<ExceptionHandlerMiddleware> logger;

    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex);
        }
    }

    private Task HandleException(HttpContext context, Exception ex)
    {
        ProblemDetails problem = ex switch
        {
            NotFoundException e => Problem(StatusCodes.Status404NotFound, "Not Found", e.Message),
            AppValidationException e => ValidationProblem(e.ValidationErrors),
            BusinessRuleException e => Problem(StatusCodes.Status400BadRequest, "Bad Request", e.Message),
// #if IDENTITY
            AuthenticationException e => Problem(StatusCodes.Status401Unauthorized, "Unauthorized", e.Message),
// #endif
            NotImplementedException => Problem(StatusCodes.Status501NotImplemented, "Not Implemented"),
            _ => Problem(StatusCodes.Status500InternalServerError, "Internal Server Error"),
        };

        if (problem.Status >= StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

        if (context.Response.HasStarted)
            return Task.CompletedTask;

        context.Response.StatusCode = problem.Status!.Value;
        context.Response.ContentType = "application/problem+json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(problem, problem.GetType(), JsonOptions));
    }

    private static ProblemDetails Problem(int status, string title, string? detail = null) =>
        new()
        {
            Status = status,
            Title = title,
            Detail = detail,
        };

    private static ValidationProblemDetails ValidationProblem(IEnumerable<string> errors) =>
        new(new Dictionary<string, string[]> { ["errors"] = errors.Where(e => !string.IsNullOrWhiteSpace(e)).ToArray() })
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
        };
}

public static class ExceptionHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlerMiddleware(this IApplicationBuilder builder) =>
        builder.UseMiddleware<ExceptionHandlerMiddleware>();
}
