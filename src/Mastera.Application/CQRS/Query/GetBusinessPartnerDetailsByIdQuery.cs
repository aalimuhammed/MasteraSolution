using Mastera.Application.Common;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query
{
    public record GetBusinessPartnerDetailsByIdQuery(Guid id)
        : IQueryRequest<BusinessPartnerDetailsDTO>
    {
    }
}