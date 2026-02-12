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
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);
                var dto = request.BusinessPartnerUploadFileDTO;
                
                var fileName = await _businessPartnerRepository.GetUploadedFile(dto.BusinessPartnerId, cancellationToken);
                
                _fileServices.DeleteFile("Attachments" , fileName);

                var newFileName = await _fileServices.SaveAttachmentAsync(
                    dto.Attachments,
                    "attachments", 
                    cancellationToken);

                await _businessPartnerRepository.UpdateExisitingFileAsync(newFileName, dto, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return true;

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }

        }
    }
}
