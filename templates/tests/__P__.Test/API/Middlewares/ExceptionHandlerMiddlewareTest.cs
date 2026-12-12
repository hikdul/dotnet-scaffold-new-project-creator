using System.Text.Json;
using __P__.API.Middlewares;
using __P__.Application.Exceptions;
using __P__.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace __P__.Test.API.Middlewares;

[TestClass]
public class ExceptionHandlerMiddlewareTest
{
    private static async Task<(int Status, JsonElement Body)> Run(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = new ExceptionHandlerMiddleware(
            _ => throw exception,
            NullLogger<ExceptionHandlerMiddleware>.Instance
        );

        await middleware.Invoke(context);

        context.Response.Body.Position = 0;
        var body = await JsonSerializer.DeserializeAsync<JsonElement>(context.Response.Body);
        Assert.AreEqual("application/problem+json", context.Response.ContentType);
        return (context.Response.StatusCode, body);
    }

    [TestMethod]
    public async Task NotFoundException_returns_404()
    {
        var (status, body) = await Run(new NotFoundException("Item", 7));

        Assert.AreEqual(StatusCodes.Status404NotFound, status);
        Assert.AreEqual("Item '7' was not found.", body.GetProperty("detail").GetString());
    }

    [TestMethod]
    public async Task AppValidationException_returns_400_with_errors()
    {
        var (status, body) = await Run(new AppValidationException("Name is required."));

        Assert.AreEqual(StatusCodes.Status400BadRequest, status);
        Assert.AreEqual("Name is required.", body.GetProperty("errors").GetProperty("errors")[0].GetString());
    }

    [TestMethod]
    public async Task BusinessRuleException_returns_400_with_message()
    {
        var (status, body) = await Run(new BusinessRuleException("rule broken"));

        Assert.AreEqual(StatusCodes.Status400BadRequest, status);
        Assert.AreEqual("rule broken", body.GetProperty("detail").GetString());
    }
// #if IDENTITY

    [TestMethod]
    public async Task AuthenticationException_returns_401()
    {
        var (status, _) = await Run(new AuthenticationException("Invalid credentials."));

        Assert.AreEqual(StatusCodes.Status401Unauthorized, status);
    }
// #endif

    [TestMethod]
    public async Task Unexpected_exception_returns_500_without_internal_details()
    {
        var (status, body) = await Run(new InvalidOperationException("secret internals"));

        Assert.AreEqual(StatusCodes.Status500InternalServerError, status);
        Assert.DoesNotContain("secret internals", body.ToString());
    }
}
