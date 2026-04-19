using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Query
{
    public record GetBusinessPartnersThatExpireSoonQuery()
        : IQueryRequest<byte[]>;
}