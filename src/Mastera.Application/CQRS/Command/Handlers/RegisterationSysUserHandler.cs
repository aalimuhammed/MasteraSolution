using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.DTO;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal class RegisterationSysUserHandler : ICommandRequestHandler<RegisterationSysUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordServices _passwordServices;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailServices _emailServices;
        public RegisterationSysUserHandler(
            IUserRepository userRepository ,
            IPasswordServices passwordServices,
            IUnitOfWork unitOfWork,
            IEmailServices emailServices)
        {
            _userRepository = userRepository;
            _passwordServices = passwordServices;
            _unitOfWork = unitOfWork;
            _emailServices = emailServices;
        }
        public async Task<bool> HandlerAsync(
            RegisterationSysUserCommand request, CancellationToken cancellationToken = default)
        {
            var dto = request.SysUserCreationDTO;

            var userToCreate = new SysUserCreationDTO
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = _passwordServices.HashPassword(dto.Password) , 
                CompanyCode = dto.CompanyCode
            };

            var registered = await _userRepository.Registeration(userToCreate, cancellationToken);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _ = _emailServices.SendEmailAsync(
                userToCreate.Email,
                "Mastera Account Created",
                "Your Account has been created and not active yet to activate please contact IT Applications Support Team" , 
                cancellationToken);

            return registered;
        }
    }
}