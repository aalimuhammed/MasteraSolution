using Mastera.Application.Abstraction;
using Mastera.Domain.Enums;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Mastera.Infrastructure.Authentication;
internal class JWTGenerator : IJWTGenerator
{
	private readonly JwtSettings _jwtSettings;
	public JWTGenerator(IOptions<JwtSettings> jwtSettings)
	{
		_jwtSettings = jwtSettings.Value;
	}
	public string CreateToken(Guid userId , SysUserRoles roles)
	{
        var claims = new[]
			  {
				  new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
				  new Claim(ClaimTypes.Role, roles.ToString()),
				  new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
			  };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
		var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer: _jwtSettings.Issuer,
			audience: _jwtSettings.Audience,
			claims: claims,
			expires: DateTime.Now.AddMinutes(_jwtSettings.ExpirationInMinutes),
			signingCredentials: credentials
		);
		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}