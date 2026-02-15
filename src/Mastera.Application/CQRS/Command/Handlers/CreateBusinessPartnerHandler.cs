using Mastera.Application.Abstraction;
using Mastera.Application.Common.Mediator;
using Mastera.Application.Extensions;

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
            var maxCursor = await _businessPartnerRepository.GetMaxCursorId(cancellationToken);

            var currentCursorId = maxCursor + 1;

            var dto = request.BusinessPartnerSyncDtos;
     
                var entity = dto.ToBusinessEntity();
                entity.CursorId = currentCursorId++;

                var existing = await _businessPartnerRepository
                                  .GetByPartnerNumberWithDetailsAsync(
                                      entity.PartnerNumber,
                                      cancellationToken);

                if (existing == null)
                {
                    _businessPartnerRepository.AddAsync(entity , cancellationToken);
                }
                else
                {
                    existing.Name1 = entity.Name1;
                    existing.Name2 = entity.Name2;
                    existing.Name3 = entity.Name3;
                    existing.BlockReason = entity.BlockReason;
                    existing.BusinessGroup = entity.BusinessGroup;
                    existing.Indicator = entity.Indicator;
                    existing.Street = entity.Street;
                    existing.Phone1 = entity.Phone1;
                    existing.Phone2 = entity.Phone2;
                    existing.Fax = entity.Fax;
                    existing.SearchTerm1 = entity.SearchTerm1;
                    existing.SearchTerm2 = entity.SearchTerm2;
                    existing.TaxStatus = entity.TaxStatus;
                    existing.Status = entity.Status;
                    existing.Class = entity.Class;
                    existing.CursorId = entity.CursorId;

                    _businessPartnerRepository.ReplaceChildCollections(existing, entity);
                }


            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
