using Mastera.Application.Abstraction;
using Mastera.Application.DTO;
using Mastera.Domain.Entities;
using Mastera.Domain.Enums;
using Mastera.Infrastructure.InfrastructureDb;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Expressions;

namespace Mastera.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly MasteraDbContext _dbContext;
        public UserRepository(MasteraDbContext masteraDbContext)
        {
            _dbContext = masteraDbContext;
        }
        public async Task<SysUsers?> FindAsync(
           Expression<Func<SysUsers, bool>>? predicate,
           CancellationToken cancellationToken = default)
        {
            IQueryable<SysUsers> query = _dbContext.SysUsers;

            if (predicate != null)
                query = query.Where(predicate);

            return await query.FirstOrDefaultAsync(cancellationToken);
        }
        public async Task UpdateAsync(SysUsers sysUser, CancellationToken cancellationToken = default)
        {
            _dbContext.SysUsers.Update(sysUser);
            await Task.CompletedTask;
        }
        public async Task<bool> Login(
            string email, string password, CancellationToken cancellationToken = default)
        {
            var userExist = await _dbContext.SysUsers
                                .Where(x => x.Email == email && x.Password == password)
                                .FirstOrDefaultAsync(cancellationToken);

            if (userExist is null)
            {
                return false;
            }
            return true;
        }
        public async Task<bool> Registeration(
            SysUserCreationDTO sysUserCreationDTO, CancellationToken cancellationToken = default)
        {
            var exists = await _dbContext.SysUsers
                                .AnyAsync(x => x.Email == sysUserCreationDTO.Email, cancellationToken);
            if (exists)
                throw new DuplicateNameException("An Employee with the same email already exists.");

            var sysUser = new SysUsers 
            { 
                FullName = sysUserCreationDTO.FullName, 
                Email = sysUserCreationDTO.Email, 
                Password = sysUserCreationDTO.Password ,
                CompanyCode = sysUserCreationDTO.CompanyCode,
                Roles = SysUserRoles.Employee
            };

            await _dbContext.SysUsers.AddAsync(sysUser);
            return true;
        }
    }
}
