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
                .GetByPartnerNumberWithDetailsAsync(
                    request.BusinessPartnerSyncDtos.PartnerNumber,
                    cancellationToken);

            if (existing != null)
            {
                var updatedEntity = request.BusinessPartnerSyncDtos
                            .ToBusinessEntity();

                if (updatedEntity.Companies.Any() || 
                    updatedEntity.Industries.Any() || 
                    updatedEntity.Identifications.Any())
                {

                    _businessPartnerRepository.ReplaceChildCollections(existing, updatedEntity);
                }

                existing.Name1 = updatedEntity.Name1;
                existing.Name2 = updatedEntity.Name2;
                existing.Name3 = updatedEntity.Name3;
                existing.BlockReason = updatedEntity.BlockReason;
                existing.BusinessGroup = updatedEntity.BusinessGroup;
                existing.Indicator = updatedEntity.Indicator;
                existing.Street = updatedEntity.Street;
                existing.Phone1 = updatedEntity.Phone1;
                existing.Phone2 = updatedEntity.Phone2;
                existing.Fax = updatedEntity.Fax;
                existing.SearchTerm1 = updatedEntity.SearchTerm1;
                existing.SearchTerm2 = updatedEntity.SearchTerm2;
                existing.TaxStatus = updatedEntity.TaxStatus;
                existing.Status = updatedEntity.Status;
                existing.Class = updatedEntity.Class;

               // _businessPartnerRepository.UpdateBusinessPartner(existing);

               // throw new DuplicateNameException("Cannot have Duplicated Partner Number");
            }
            else
            {
                var maxCursor = await _businessPartnerRepository
                      .GetMaxCursorId(cancellationToken);

                if (maxCursor is null)
                {
                    maxCursor = 1;
                }

                var entity = request.BusinessPartnerSyncDtos
                    .ToBusinessEntity();

                entity.CursorId = (int)(maxCursor + 1);

                await _businessPartnerRepository
                    .AddAsync(entity, cancellationToken);

            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
