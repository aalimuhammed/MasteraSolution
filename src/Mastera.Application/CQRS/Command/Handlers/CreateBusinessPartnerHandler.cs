using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.Extensions;
using System.Data;

namespace Mastera.Application.CQRS.Command.Handlers
{
    internal class CreateBusinessPartnerHandler 
        : ICommandRequestHandler<CreateBusinessPartnerCommand, bool>
    {
        private readonly IBusinessPartnerRepository _businessPartnerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreateBusinessPartnerHandler(
            IBusinessPartnerRepository businessPartnerRepository, 
            IUnitOfWork unitOfWork)
        {
            _businessPartnerRepository = businessPartnerRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> HandlerAsync(
            CreateBusinessPartnerCommand request, CancellationToken cancellationToken = default)
        {
            var existing = await _businessPartnerRepository
                .GetBusinessPartnerByPartnerNumberAsync(
                    request.BusinessPartnerSyncDtos.PartnerNumber,
                    cancellationToken);

            if (existing != null)
            {
                throw new DuplicateNameException("Cannot have Duplicated Partner Number");
            }

            var maxCursor = await _businessPartnerRepository
                  .GetMaxCursorId(cancellationToken);

            if(maxCursor is null)
            {
                maxCursor = 1;
            }

            var entity = request.BusinessPartnerSyncDtos
                .ToBusinessEntity();

            entity.CursorId = (int)(maxCursor + 1);

            await _businessPartnerRepository
                .AddAsync(entity, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
