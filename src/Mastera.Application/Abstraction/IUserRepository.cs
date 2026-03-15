using Mastera.Application.DTO;
using Mastera.Domain.Entities;
using System.Linq.Expressions;

namespace Mastera.Application.Abstraction
{
    public interface IUserRepository
    {
        Task<SysUsers?> FindAsync(
                Expression<Func<SysUsers, bool>> predicate,
                CancellationToken cancellationToken = default);
        Task<bool> Registeration(SysUserCreationDTO sysUserCreationDTO, CancellationToken cancellationToken = default);
        Task UpdateAsync(SysUsers sysUser, CancellationToken cancellationToken = default);
    }
}
