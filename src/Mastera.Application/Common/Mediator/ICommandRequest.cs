namespace Mastera.Application.Common.Mediator
{
    public interface ICommandRequest { }

    public interface ICommandRequest<out TResponse> { }
}