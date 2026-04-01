using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal class GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryHandler
        : IQueryRequestHandler<GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery, CountDTO>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;

        public GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryHandler(IBusinessPartnerRepository businessPartnerRepository)
        {
            _businessPartnerRepository = businessPartnerRepository;
        }

        public async Task<CountDTO> HandlerAsync(GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryQuery request, CancellationToken cancellationToken)
        {
            var count = await _businessPartnerRepository.GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryAsync
                (request.companyCode, request.category, request.status, cancellationToken);

            return count;
        }
    }
}
