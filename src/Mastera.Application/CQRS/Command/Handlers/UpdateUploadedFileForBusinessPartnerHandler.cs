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

            var oldFileName = await _businessPartnerRepository
                .GetUploadedFile(dto.BusinessPartnerId, cancellationToken);

            var newFileName = await _fileServices.SaveAttachmentAsync(
                dto.Attachments,
                "attachments",
                cancellationToken);

            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                await _businessPartnerRepository
                    .UpdateExisitingFileAsync(newFileName, dto, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _fileServices.DeleteFile("attachments", oldFileName);

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);

                _fileServices.DeleteFile("attachments", newFileName);

                throw;
            }

        }
    }
}