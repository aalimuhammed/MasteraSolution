using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command
{
    public record UploadAllFilesCommands : ICommandRequest<bool>;
}