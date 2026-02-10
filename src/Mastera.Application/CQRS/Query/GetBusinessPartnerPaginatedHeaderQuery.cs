using Mastera.Application.Common;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query
{
    public record GetBusinessPartnerPaginatedHeaderQuery(SearchRequest searchRequest)
        : IQueryRequest<PaginatedResult<BusinessHeaderDTO>>;
}