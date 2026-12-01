namespace Newsletter.Kernel.Messaging;

public interface ICommand<TResult> : IRequest<TResult>
{
}
