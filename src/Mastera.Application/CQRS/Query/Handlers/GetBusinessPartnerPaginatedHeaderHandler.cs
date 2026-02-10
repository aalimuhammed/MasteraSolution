using Mastera.Application.Abstraction;
using Mastera.Application.Common;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal class GetBusinessPartnerPaginatedHeaderHandler
        : IQueryRequestHandler<GetBusinessPartnerPaginatedHeaderQuery, PaginatedResult<BusinessHeaderDTO>>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        public GetBusinessPartnerPaginatedHeaderHandler(
            IBusinessPartnerRepository businessPartnerRepository)
        {
            _businessPartnerRepository = businessPartnerRepository;
        }
        public async Task<PaginatedResult<BusinessHeaderDTO>> HandlerAsync
            (GetBusinessPartnerPaginatedHeaderQuery request, CancellationToken cancellationToken)
        {
            var businessPartner =  
                await _businessPartnerRepository.GetPaginatedBusinessPartners
                (request.searchRequest, cancellationToken);
            
            return new PaginatedResult<BusinessHeaderDTO>()
            {
                Items = businessPartner.Items.Select(bp => new BusinessHeaderDTO
                {
                    Id = bp.Id,
                    BPSAPCode = bp.PartnerNumber,
                    CompanyCode = bp.CompanyCode,
                    Name1 = bp.Name1,
                    Name2 = bp.Name2,
                    SearchTerm1 = bp.SearchTerm1,
                    SearchTerm2 = bp.SearchTerm2,
                    Type = bp.Indicator,
                    Status = bp.Status,
                    IsFileAttached = bp.IsFileAttached
                }).ToList(),
                NextCursor = businessPartner.NextCursor,
                HasNextPage = businessPartner.HasNextPage
            };
        }
    }
}
