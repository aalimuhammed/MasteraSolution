using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal sealed class GetBusinessPartnersExpirationHandler
        : IQueryRequestHandler<GetBusinessPartnersExpirationQuery, ExpiredCountLastHundredDaysDTO>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        public GetBusinessPartnersExpirationHandler(IBusinessPartnerRepository businessPartnerRepository)
        {
            _businessPartnerRepository = businessPartnerRepository;
        }
        public async Task<ExpiredCountLastHundredDaysDTO> HandlerAsync(GetBusinessPartnersExpirationQuery request, CancellationToken cancellationToken)
        {
            return await _businessPartnerRepository.GetExpiringInNextHundredDaysAsync(cancellationToken);
        }
    }
}