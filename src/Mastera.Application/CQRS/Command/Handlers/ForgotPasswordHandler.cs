using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal class ForgotPasswordHandler : ICommandRequestHandler<ForgotPasswordCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailServices _emailServices;
        private readonly IURLServices _urlServices;
        public ForgotPasswordHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IEmailServices emailServices,
            IURLServices urlServices)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _emailServices = emailServices;
            _urlServices = urlServices;
        }

        public async Task<bool> HandlerAsync(
            ForgotPasswordCommand request, CancellationToken cancellationToken = default)
        {
            var email = request.Request.Email;
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty");

            var user = await _userRepository.FindAsync(x => x.Email == email && x.isActive, cancellationToken);
            if (user is null)
            {
                throw new Exception("No active user found with the provided email");
            }

            // generate token
            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("=","\n");
            user.ResetPasswordToken = token.Trim();
            user.ResetPasswordExpires = DateTime.UtcNow.AddMinutes(10);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resetLink = $"{_urlServices.GetLocalUrl()}resetpassword?token={Uri.EscapeDataString(token.Trim())}";// caller should prepend frontend/base url

            var body = $"<p>To reset your password, click the link below (valid for 10 minutes):</p><p><a href=\"{resetLink}\">Reset Password</a></p>";

            _ = _emailServices.SendEmailAsync(user.Email, "Reset your Mastera password", body, false,cancellationToken);

            return true;
        }
    }
}