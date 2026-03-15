using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal class UpdateUploadedFileForBusinessPartnerHandler
        : ICommandRequestHandler<UpdateUploadedFileForBusinessPartnerCommand, bool>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileServices _fileServices;
        public UpdateUploadedFileForBusinessPartnerHandler(
                IBusinessPartnerRepository businessPartnerRepository,
                IUnitOfWork unitOfWork,
                IFileServices fileServices)
        {
            _businessPartnerRepository = businessPartnerRepository;
            _unitOfWork = unitOfWork;
            _fileServices = fileServices;
        }

        public async Task<bool> HandlerAsync(UpdateUploadedFileForBusinessPartnerCommand request, 
            CancellationToken cancellationToken = default)
        {
            var dto = request.BusinessPartnerUploadFileDTO;

            // 1️⃣ Get old file name (fast DB call, no transaction)
            var oldFileName = await _businessPartnerRepository
                .GetUploadedFile(dto.BusinessPartnerId, cancellationToken);

            // 2️⃣ Save new file FIRST (no DB transaction yet)
            var newFileName = await _fileServices.SaveAttachmentAsync(
                dto.Attachments,
                "attachments",
                cancellationToken);

            try
            {
                // 3️⃣ Start transaction only for DB update
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                await _businessPartnerRepository
                    .UpdateExisitingFileAsync(newFileName, dto, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                // 4️⃣ Delete old file AFTER DB success
                _fileServices.DeleteFile("attachments", oldFileName);

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);

                // Clean up newly uploaded file if DB failed
                _fileServices.DeleteFile("attachments", newFileName);

                throw;
            }

        }
    }
}
