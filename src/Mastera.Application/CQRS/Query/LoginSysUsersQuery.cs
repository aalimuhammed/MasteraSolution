using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Query
{
    public record LoginSysUsersQuery(string Email, string Password)
        : IQueryRequest<LoginResponseDTO>;
}