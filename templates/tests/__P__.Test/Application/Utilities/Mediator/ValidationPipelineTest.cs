using __P__.Application.Exceptions;
using __P__.Application.Utilities.Mediator;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace __P__.Test.Application.Utilities.Mediator;

[TestClass]
public class ValidationPipelineTest
{
    public record Rename(string Name, List<string> Log) : IRequest<string>;

    public class RenameValidator : AbstractValidator<Rename>
    {
        public RenameValidator() => RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
    }

    public class RenameHandler : IRequestHandler<Rename, string>
    {
        public Task<string> Handle(Rename request)
        {
            request.Log.Add("handled");
            return Task.FromResult(request.Name);
        }
    }

    private static IMediator BuildMediator()
    {
        var services = new ServiceCollection();
        services.AddTransient<IMediator, MediatorSimple>();
        services.AddScoped<IRequestHandler<Rename, string>, RenameHandler>();
        services.AddScoped<IValidator<Rename>, RenameValidator>();
        return services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [TestMethod]
    public async Task Invalid_request_throws_AppValidationException_and_skips_the_handler()
    {
        var log = new List<string>();

        var ex = await Assert.ThrowsExactlyAsync<AppValidationException>(() => BuildMediator().Send(new Rename("", log)));

        CollectionAssert.Contains(ex.ValidationErrors, "Name is required.");
        Assert.IsEmpty(log);
    }

    [TestMethod]
    public async Task Valid_request_reaches_the_handler()
    {
        var log = new List<string>();

        var result = await BuildMediator().Send(new Rename("ok", log));

        Assert.AreEqual("ok", result);
        CollectionAssert.AreEqual(new[] { "handled" }, log);
    }
}
