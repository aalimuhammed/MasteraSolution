using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Query;

public record GetFileNameByIdForBusinessPartnerQuery(Guid businessPartnerId)
    : IQueryRequest<string>;