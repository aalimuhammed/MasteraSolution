using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Command
{
    public record UploadFileForBusinessPartnerCommand
        (BusinessPartnerUploadFileDTO BusinessPartnerUploadFileDTO)
        : ICommandRequest<bool>;
}