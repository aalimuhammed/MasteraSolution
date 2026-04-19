using Mastera.Domain.Entities;
using Mastera.Domain.Enums;
using Mastera.Infrastructure.InfrastructureDb;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mastera.Infrastructure.Seeds
{
    public static class SeedData
    {
        public static async Task Initialize(MasteraDbContext context)
        {
            await SeedSysUser(context);
        }

        private static async Task SeedSysUser(MasteraDbContext context)
        {
            if (!context.SysUsers.Any())
            {
                await context.SysUsers.AddRangeAsync(
                      new SysUsers
                      {
                          FullName = "Karim Mousa",
                          Email = "karim.mousa@siac-construction.com",
                          Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                          Roles = SysUserRoles.Admin,
                          isActive = true
                      },

                       new SysUsers
                       {
                           FullName = "Abdelrahman Ali",
                           Email = "abdelrahman.ali@siac-construction.com",
                           Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                           Roles = SysUserRoles.Employee,
                           isActive = true
                       },

                       new SysUsers
                       {
                           FullName = "Amr Rafaat",
                           Email = "amr.raafat@siac-construction.com",
                           Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                           Roles = SysUserRoles.Admin,
                           isActive = true
                       },
                       
                       new SysUsers
                       {
                           FullName = "Ahmed Atef",
                           Email = "ahmed.atef@siac-construction.com",
                           Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                           Roles = SysUserRoles.Admin,
                           isActive = true
                       }
                  );
                await context.SaveChangesAsync();
            }
        }
    }
}
