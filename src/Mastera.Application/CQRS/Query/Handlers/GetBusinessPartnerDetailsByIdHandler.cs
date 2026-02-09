using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal class GetBusinessPartnerDetailsByIdHandler
        : IQueryRequestHandler<GetBusinessPartnerDetailsByIdQuery, BusinessPartnerDetailsDTO>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        public GetBusinessPartnerDetailsByIdHandler(IBusinessPartnerRepository businessPartnerRepository)
        {
            _businessPartnerRepository = businessPartnerRepository;
        }
        public async Task<BusinessPartnerDetailsDTO> HandlerAsync(
            GetBusinessPartnerDetailsByIdQuery request, CancellationToken cancellationToken)
        {
            var businessPartner = await 
                _businessPartnerRepository.GetBusinessPartnerDetailsById(request.id, cancellationToken);
            
            if (businessPartner is null)
                throw new KeyNotFoundException($"Business Partner with id {request.id} not found.");

            return businessPartner;
        }
    }
}
