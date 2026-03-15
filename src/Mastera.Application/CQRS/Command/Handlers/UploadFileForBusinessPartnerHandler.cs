using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal class UploadFileForBusinessPartnerHandler 
        : ICommandRequestHandler<UploadFileForBusinessPartnerCommand, bool>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileServices _fileServices;
        public UploadFileForBusinessPartnerHandler
            (IBusinessPartnerRepository businessPartnerRepository, 
             IUnitOfWork unitOfWork, 
             IFileServices fileServices)
        {
            _businessPartnerRepository = businessPartnerRepository;
            _unitOfWork = unitOfWork;
            _fileServices = fileServices;
        }
        public async Task<bool> HandlerAsync
            (UploadFileForBusinessPartnerCommand request, CancellationToken cancellationToken = default)
        {
            var dto = request.BusinessPartnerUploadFileDTO;

            // 1️⃣ Save file first (NO transaction)
            var fileName = await _fileServices
                .SaveAttachmentAsync(dto.Attachments, "attachments", cancellationToken);

            try
            {
                // 2️⃣ Start transaction only for DB work
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                await _businessPartnerRepository
                    .UploadFileAsync(fileName, dto, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);

                // Clean up file if DB fails
                _fileServices.DeleteFile("attachments", fileName);

                throw;
            }

        }
    }
}
