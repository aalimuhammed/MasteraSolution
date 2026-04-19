using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal sealed class GenerateExcelForBusinessPartnerHandler
        : ICommandRequestHandler<GenerateExcelForBusinessPartnerCommand, byte[]>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        private readonly IExcelExportService _excelExportService;
        public GenerateExcelForBusinessPartnerHandler(
            IBusinessPartnerRepository businessPartnerRepository,
            IExcelExportService excelExportService)
        {
               _businessPartnerRepository = businessPartnerRepository;
               _excelExportService = excelExportService;
        }
        public async Task<byte[]> HandlerAsync(
            GenerateExcelForBusinessPartnerCommand request, CancellationToken cancellationToken = default)
        {
            var businessPartners = await _businessPartnerRepository.GenerateExcelForBusinessPartners(
                request.ExcelExportDTO, cancellationToken);

            var excelFile = await _excelExportService.ExportToExcelAsync(businessPartners);
            return excelFile;
        }
    }
}
