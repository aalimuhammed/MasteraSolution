using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal class GetFileNameByIdForBusinessPartnerHandler
        : IQueryRequestHandler<GetFileNameByIdForBusinessPartnerQuery, string>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        public GetFileNameByIdForBusinessPartnerHandler(
            IBusinessPartnerRepository businessPartnerRepository)
        {
            _businessPartnerRepository = businessPartnerRepository;
        }
        public async Task<string> HandlerAsync(GetFileNameByIdForBusinessPartnerQuery request, 
            CancellationToken cancellationToken)
        {
            return await _businessPartnerRepository.GetUploadedFile(request.businessPartnerId , cancellationToken);
        }
    }
}
