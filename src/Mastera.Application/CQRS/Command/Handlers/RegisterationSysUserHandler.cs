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

            var emailBody = $@"
            Dear {dto.FullName},

            Please be informed that your account has been successfully created .

            Kindly note that your account is currently pending approval. You will be notified once it has been reviewed and activated by the administrator.

            Thank you for your patience.";

            await _emailServices.SendEmailAsync(
                userToCreate.Email,
                "Mastera Account Created",
                emailBody, 
                true,
                cancellationToken);

            return registered;
        }
    }
}