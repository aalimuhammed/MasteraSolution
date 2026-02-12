using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Command
{
    public record UpdateUploadedFileForBusinessPartnerCommand
        (BusinessPartnerUploadFileDTO BusinessPartnerUploadFileDTO)
        : ICommandRequest<bool>;
}
