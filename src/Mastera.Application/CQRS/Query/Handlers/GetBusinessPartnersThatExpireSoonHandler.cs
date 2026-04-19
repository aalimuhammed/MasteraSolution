using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal sealed class GetBusinessPartnersThatExpireSoonHandler
        : IQueryRequestHandler<GetBusinessPartnersThatExpireSoonQuery, byte[]>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        private readonly IExcelExportService _excelExportService;
        public GetBusinessPartnersThatExpireSoonHandler(
            IBusinessPartnerRepository businessPartnerRepository, 
            IExcelExportService excelExportService)
        {
            _businessPartnerRepository = businessPartnerRepository;
            _excelExportService = excelExportService;
        }
        public async Task<byte[]> HandlerAsync(
            GetBusinessPartnersThatExpireSoonQuery request, 
            CancellationToken cancellationToken)
        {
            var result = await _businessPartnerRepository.GetBusinessPartnerExpiringSoonAsync(cancellationToken);
            var excelResult = await _excelExportService.ExportToExcelAsync(result);
            return excelResult;
        }
    }
}