namespace Newsletter.Kernel.Messaging.Pipeline;

internal static class HandlerPipeline
{
    public static object Create(IServiceProvider services, Type handlerInterface, object handler)
    {
        var arguments = handlerInterface.GetGenericArguments();
        var requestType = arguments[0];
        var resultType = arguments[1];
        var isCommand = requestType.GetInterfaces().Any(type =>
            type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ICommand<>));

        return new HandlerPipelineBuilder(services, requestType, resultType, handler)
            .WrapIf(isCommand, typeof(UnitOfWorkDecorator<,>))
            .Wrap(typeof(ValidationDecorator<,>))
            .Wrap(typeof(LoggingDecorator<,>))
            .Build();
    }
}
