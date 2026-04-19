using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query
{
    public record GetBusinessPartnersExpirationQuery
        : IQueryRequest<ExpiredCountLastHundredDaysDTO>;
}