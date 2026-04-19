using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal sealed class UploadAllFilesHandler : ICommandRequestHandler<UploadAllFilesCommands, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileServices _fileServices;
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        public UploadAllFilesHandler(
            IUnitOfWork unitOfWork, 
            IFileServices fileServices, 
            IBusinessPartnerRepository businessPartnerRepository)
        {
            _unitOfWork = unitOfWork;
            _fileServices = fileServices;
            _businessPartnerRepository = businessPartnerRepository;
        }
        public async Task<bool> HandlerAsync(UploadAllFilesCommands request, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var files = _fileServices.GetAllFiles("attachments");

                foreach (var file in files)
                {
                    var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file);

                    var businessPartner = await _businessPartnerRepository
                        .GetBusinessPartnerByTaxId(fileNameWithoutExt, cancellationToken);

                    if (businessPartner is not null)
                    {
                        _businessPartnerRepository
                            .UploadFileForBusinessPartner(file, businessPartner , cancellationToken);
                    }
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return true;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}