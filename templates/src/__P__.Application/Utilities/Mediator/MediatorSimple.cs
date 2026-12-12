using System.Reflection;
using System.Runtime.ExceptionServices;
using __P__.Application.Exceptions;
using FluentValidation;

namespace __P__.Application.Utilities.Mediator;

/// <summary>
/// Resolves the handler of a request from DI and calls it. When an
/// <see cref="IValidator{T}"/> is registered for the request, it runs first and
/// a failure throws <see cref="AppValidationException"/> (the handler is not called).
/// </summary>
public class MediatorSimple : IMediator
{
    private readonly IServiceProvider serviceProvider;

    public MediatorSimple(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await Validate(request);

        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = ResolveHandler(handlerType, request);
        return await (Task<TResponse>)InvokeHandle(handlerType, handler, request);
    }

    public async Task Send(IRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await Validate(request);

        var handlerType = typeof(IRequestHandler<>).MakeGenericType(request.GetType());
        var handler = ResolveHandler(handlerType, request);
        await (Task)InvokeHandle(handlerType, handler, request);
    }

    private object ResolveHandler(Type handlerType, object request)
    {
        return serviceProvider.GetService(handlerType)
            ?? throw new MediatorException($"No handler registered for {request.GetType().Name}");
    }

    private static object InvokeHandle(Type handlerType, object handler, object request)
    {
        try
        {
            return handlerType.GetMethod("Handle")!.Invoke(handler, [request])!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // A handler that throws before its first await: surface the real exception.
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }

    private async Task Validate(object request)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
        if (serviceProvider.GetService(validatorType) is not IValidator validator)
            return;

        var result = await validator.ValidateAsync(new ValidationContext<object>(request));
        if (!result.IsValid)
            throw new AppValidationException(result);
    }
}
