using Mastera.Domain.Base;
using Mastera.Domain.Enums;

namespace Mastera.Domain.Entities
{
    public class SysUsers : BaseEntity
    {
        public string FullName {  get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public SysUserRoles Roles { get; set; }
        public bool isActive { get; set; } = false;
        public string? ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordExpires { get; set; }
    }
}