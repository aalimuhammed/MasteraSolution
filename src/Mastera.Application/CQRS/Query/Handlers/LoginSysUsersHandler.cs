using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;
using System.ComponentModel.DataAnnotations;

namespace Mastera.Application.CQRS.Query.Handlers
{
    internal class LoginSysUsersHandler : IQueryRequestHandler<LoginSysUsersQuery, LoginResponseDTO>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJWTGenerator _jwtGenerator;
        private readonly IPasswordServices _passwordServices;
        public LoginSysUsersHandler(
            IUserRepository userRepository , 
            IJWTGenerator jwtGenerator ,
            IPasswordServices passwordServices)
        {
            _userRepository = userRepository;
            _jwtGenerator = jwtGenerator;
            _passwordServices = passwordServices;
        }
        public async Task<LoginResponseDTO> HandlerAsync(LoginSysUsersQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email)
                    || string.IsNullOrEmpty(request.Password))
            {
                throw new ValidationException("Email or Password cannot be empty");
            }

            var notverifyedEmail = await _userRepository.FindAsync(
             x => x.Email == request.Email && !x.isActive,
             cancellationToken);

            if(notverifyedEmail != null && _passwordServices.VerifyPassword(request.Password, notverifyedEmail.Password))
            {
                throw new ValidationException("Your email is not verified yet and pending approval");
            }

            var sysUser = await _userRepository.FindAsync(
                x => x.Email == request.Email && x.isActive,
                cancellationToken);

            if (sysUser == null || !_passwordServices.VerifyPassword(request.Password, sysUser.Password))
            {
                return new LoginResponseDTO
                {
                    IsSuccess = false,
                    Role = null,
                    Token = null,
                    UserId = null,
                };
            }

            var token = _jwtGenerator.CreateToken(sysUser.Id, sysUser.Roles);

            var loginResponse = new LoginResponseDTO
            {
                IsSuccess = true,
                Role = sysUser.Roles.ToString(),
                Token = token,
                UserId = sysUser.Id,
                FullName = sysUser.FullName
            };

            return loginResponse;
        }
    }
}
