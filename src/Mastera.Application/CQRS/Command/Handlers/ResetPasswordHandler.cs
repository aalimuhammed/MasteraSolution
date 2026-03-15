using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal class ResetPasswordHandler : ICommandRequestHandler<ResetPasswordCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordServices _passwordServices;
        public ResetPasswordHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IPasswordServices passwordServices)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _passwordServices = passwordServices;
        }

        public async Task<bool> HandlerAsync(ResetPasswordCommand request, CancellationToken cancellationToken = default)
        {
            var token = request.Request.Token.Trim();
            var newPassword = request.Request.NewPassword;
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Token or NewPassword cannot be empty");

            var user = await _userRepository.FindAsync(x => x.ResetPasswordToken!.Trim() == token && x.isActive, cancellationToken);
            if (user is null || !user.ResetPasswordExpires.HasValue || user.ResetPasswordExpires.Value < DateTime.UtcNow)
            {
                return false;
            }

            user.Password = _passwordServices.HashPassword(newPassword);
            user.ResetPasswordToken = null;
            user.ResetPasswordExpires = null;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
