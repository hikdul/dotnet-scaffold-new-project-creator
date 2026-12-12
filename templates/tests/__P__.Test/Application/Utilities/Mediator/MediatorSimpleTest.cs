using __P__.Application.Exceptions;
using __P__.Application.Utilities.Mediator;
using __P__.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace __P__.Test.Application.Utilities.Mediator;

[TestClass]
public class MediatorSimpleTest
{
    public record Ping(string Value) : IRequest<string>;

    public class PingHandler : IRequestHandler<Ping, string>
    {
        public Task<string> Handle(Ping request) => Task.FromResult(request.Value + "-pong");
    }

    public record Notify(List<string> Log) : IRequest;

    public class NotifyHandler : IRequestHandler<Notify>
    {
        public Task Handle(Notify request)
        {
            request.Log.Add("handled");
            return Task.CompletedTask;
        }
    }

    public record Explode : IRequest<int>;

    public class ExplodeHandler : IRequestHandler<Explode, int>
    {
        public Task<int> Handle(Explode request) => throw new BusinessRuleException("rule broken");
    }

    private static IMediator BuildMediator(Action<IServiceCollection> register)
    {
        var services = new ServiceCollection();
        services.AddTransient<IMediator, MediatorSimple>();
        register(services);
        return services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [TestMethod]
    public async Task Send_returns_the_handler_response()
    {
        var mediator = BuildMediator(s => s.AddScoped<IRequestHandler<Ping, string>, PingHandler>());

        Assert.AreEqual("ping-pong", await mediator.Send(new Ping("ping")));
    }

    [TestMethod]
    public async Task Send_without_response_runs_the_handler()
    {
        var mediator = BuildMediator(s => s.AddScoped<IRequestHandler<Notify>, NotifyHandler>());
        var log = new List<string>();

        await mediator.Send(new Notify(log));

        CollectionAssert.AreEqual(new[] { "handled" }, log);
    }

    [TestMethod]
    public async Task Send_throws_MediatorException_when_no_handler_is_registered()
    {
        var mediator = BuildMediator(_ => { });

        await Assert.ThrowsExactlyAsync<MediatorException>(() => mediator.Send(new Ping("x")));
    }

    [TestMethod]
    public async Task Send_surfaces_the_exception_thrown_by_the_handler()
    {
        var mediator = BuildMediator(s => s.AddScoped<IRequestHandler<Explode, int>, ExplodeHandler>());

        var ex = await Assert.ThrowsExactlyAsync<BusinessRuleException>(() => mediator.Send(new Explode()));
        Assert.AreEqual("rule broken", ex.Message);
    }
}
