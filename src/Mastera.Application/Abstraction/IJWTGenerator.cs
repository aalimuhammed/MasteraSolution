using Mastera.Domain.Enums;

namespace Mastera.Application.Abstraction
{
    public interface IJWTGenerator
    {
        string CreateToken(Guid userId, SysUserRoles role);
    }
}