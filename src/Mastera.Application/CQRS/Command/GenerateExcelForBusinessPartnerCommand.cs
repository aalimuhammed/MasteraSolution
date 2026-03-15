using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Command
{
    public record GenerateExcelForBusinessPartnerCommand(ExcelExportDTO ExcelExportDTO)
        : ICommandRequest<byte[]>;
}