using Microsoft.Extensions.DependencyInjection;

namespace Newsletter.Kernel.Messaging.Pipeline;

internal sealed class HandlerPipelineBuilder(IServiceProvider services, Type requestType, Type resultType, object handler)
{
    private object _current = handler;

    public HandlerPipelineBuilder Wrap(Type openDecorator)
    {
        var decorator = openDecorator.MakeGenericType(requestType, resultType);
        _current = ActivatorUtilities.CreateInstance(services, decorator, _current);
        return this;
    }

    public HandlerPipelineBuilder WrapIf(bool condition, Type openDecorator) =>
        condition ? Wrap(openDecorator) : this;

    public object Build() => _current;
}
