using Mastera.Application.Abstraction;
using Mastera.Application.Common;
using Mastera.Application.DTO;
using Mastera.Domain.Entities;
using Mastera.Infrastructure.InfrastructureDb;
using Microsoft.EntityFrameworkCore;

namespace Mastera.Infrastructure.Repository
{
    internal class BusinessPartnerRepository : IBusinessPartnerRepository
    {
        private readonly MasteraDbContext _dbContext;
        public BusinessPartnerRepository(MasteraDbContext db)
        {
            _dbContext = db;
        }
        public async Task<BusinessPartnerDetailsDTO> GetBusinessPartnerDetailsById
            (Guid id, CancellationToken cancellationToken = default)
        {
            var data = await _dbContext.BusinessPartners
                    .Where(bp => bp.Id == id)
                    .Select(bp => new
                    {
                        bp.PartnerNumber,
                        bp.Class,
                        bp.Name1,
                        bp.BlockReason,
                        BPGroup = bp.BusinessGroup,
                        Telephone1 = bp.Phone1,
                        Telephone2 = bp.Phone2,
                        FaxNumber = bp.Fax,
                        Address = bp.Street,
                        bp.TaxStatus,
                        TaxId = bp.SearchTerm1,
                        bp.Status,

                        CommercialTaxId = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "CR ID")
                            .Select(i => i.IdentificationNumber)
                            .FirstOrDefault(),

                        TaxIdValidFrom = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "Tax ID" &&
                                i.ValidFrom != null)
                            .OrderBy(i => i.ValidFrom)
                            .Select(i => i.ValidFrom)
                            .FirstOrDefault(),

                        TaxIdValidTo = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "Tax ID" &&
                                i.ValidTo != null)
                            .OrderByDescending(i => i.ValidTo)
                            .Select(i => i.ValidTo)
                            .FirstOrDefault(),

                        CommercialIdValidFrom = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "CR ID" &&
                                i.ValidFrom != null)
                            .OrderBy(i => i.ValidFrom)
                            .Select(i => i.ValidFrom)
                            .FirstOrDefault(),

                        CommercialIdValidTo = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "CR ID" &&
                                i.ValidTo != null)
                            .OrderByDescending(i => i.ValidTo)
                            .Select(i => i.ValidTo)
                            .FirstOrDefault(),

                        VatId = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "VAT ID")
                            .Select(i => i.IdentificationNumber)
                            .FirstOrDefault(),

                        VatIdValidFrom = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "VAT ID" &&
                                i.ValidFrom != null)
                            .OrderBy(i => i.ValidFrom)
                            .Select(i => i.ValidFrom)
                            .FirstOrDefault(),

                        VatIdValidTo = bp.Identifications
                            .Where(i =>
                                i.IdentificationType == "VAT ID" &&
                                i.ValidTo != null)
                            .OrderByDescending(i => i.ValidTo)
                            .Select(i => i.ValidTo)
                            .FirstOrDefault(),

                        // Combine Companies
                        Companies = string.Join(",", bp.Companies.Select(c => c.CompanyCode)),

                        //// Combine Industries
                        Industries = string.Join(",", bp.Industries.Select(i => i.Industry))
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                        if (data == null)
                            return null;

                        return new BusinessPartnerDetailsDTO
                        {
                            PartnerNumber = data.PartnerNumber,
                            Class = data.Class,
                            Name3 = data.Name1,
                            BlockReason = data.BlockReason,
                            BPGroup = data.BPGroup,
                            Telephone1 = data.Telephone1,
                            Telephone2 = data.Telephone2,
                            FaxNumber = data.FaxNumber,
                            Address = data.Address,
                            TaxStatus = data.TaxStatus,
                            TaxId = data.TaxId,
                            CommercialTaxId = data.CommercialTaxId,
                            VatId = data.VatId,
                            Status = data.Status,

                            TaxIdValidFrom = data.TaxIdValidFrom.HasValue
                                ? DateOnly.FromDateTime(data.TaxIdValidFrom.Value)
                                : null,

                            TaxIdValidTo = data.TaxIdValidTo.HasValue
                                ? DateOnly.FromDateTime(data.TaxIdValidTo.Value)
                                : null,

                            CommercialIdValidFrom = data.CommercialIdValidFrom.HasValue
                                ? DateOnly.FromDateTime(data.CommercialIdValidFrom.Value)
                                : null,

                            CommercialIdValidTo = data.CommercialIdValidTo.HasValue
                                ? DateOnly.FromDateTime(data.CommercialIdValidTo.Value)
                                : null,

                            VatIdValidFrom = data.VatIdValidFrom.HasValue
                                     ? DateOnly.FromDateTime(data.VatIdValidFrom.Value)
                                        : null,

                            VatIdValidTo = data.VatIdValidTo.HasValue
                                     ? DateOnly.FromDateTime(data.VatIdValidTo.Value)
                                        : null,

                            TaxIdExpireOn = BuildExpireStatus(data.TaxIdValidTo),
                            CommercialTaxIdExpireOn = BuildExpireStatus(data.CommercialIdValidTo),
                            VatIdExpireOn = BuildExpireStatus(data.VatIdValidTo),

                            Companies = data.Companies,
                            Industries = data.Industries,
                        };
        }

        public async Task<PaginatedResult<BusinessPartner>> GetPaginatedBusinessPartners
            (SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            var lastCursorId = searchRequest.lastCursorId;
            var pageSize = searchRequest.pageSize;

            var query = _dbContext.BusinessPartners.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchRequest.IndustryName))
            {
                query = query.Where(a => a.Indicator == searchRequest.IndustryName);
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.VendorName))
            {
                query = query.Where(a =>
                             a.Name1 == searchRequest.VendorName ||
                             a.Name2 == searchRequest.VendorName
                         );
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.SAPCode))
            {
                query = query.Where(a => a.PartnerNumber == searchRequest.SAPCode);
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.CompanyCode))
            {
                query = query.Include(a => a.Companies)
                             .Where(a => a.Companies.Any(c => c.CompanyCode == searchRequest.CompanyCode));
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.Industry))
            {
                query = query.Include(a => a.Industries)
                             .Where(a => a.Industries.Any(c => c.IndustryCode == searchRequest.Industry));
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.TaxId))
            {
                query = query.Where(a => a.SearchTerm1 == searchRequest.TaxId);
            }

            if (searchRequest.BlockedOnly.HasValue && searchRequest.BlockedOnly.Value == true)
            {
                query = query.Where(a => a.Status == "Blocked");
            }

            if (searchRequest.lastCursorId.HasValue)
            {
                query = query.Where(p => p.CursorId > lastCursorId.Value);
            }

            query = query.OrderBy(p => p.CursorId);

            var items = await query.Take(pageSize + 1).ToListAsync(cancellationToken);

            var result = new PaginatedResult<BusinessPartner>
            {
                Items = items.Take(pageSize).ToList(),
                HasNextPage = items.Count > pageSize
            };

            if (result.HasNextPage)
            {
                result.NextCursor = items.Last().CursorId.ToString();
            }

            return result;
        }

        public async Task<bool> UpdateExisitingFileAsync
            (string fileName, 
            BusinessPartnerUploadFileDTO dto, 
            CancellationToken cancellationToken = default)
        {
            var businessPartner = await _dbContext.BusinessPartners
                                   .FirstOrDefaultAsync(bp => bp.Id == dto.BusinessPartnerId)!;

            businessPartner.FileName = fileName;
            ChangeBusinessPartner(businessPartner, cancellationToken);
            return true;
        }

        public async Task<bool> UploadFileAsync
            (string fileName, 
            BusinessPartnerUploadFileDTO dto, 
            CancellationToken cancellationToken = default)
        {
            var businessPartner = await _dbContext.BusinessPartners
                                    .FirstOrDefaultAsync(bp => bp.Id == dto.BusinessPartnerId)!;

            businessPartner.FileName = fileName;
            businessPartner.IsFileAttached = true;
            ChangeBusinessPartner(businessPartner, cancellationToken);
            return true;
        }

        public async Task<string> GetUploadedFile
            (Guid businessPartnerId, CancellationToken cancellationToken = default)
        {
            var fileName = await _dbContext.BusinessPartners
                           .Where(bp => bp.Id == businessPartnerId && bp.IsFileAttached)
                           .Select(bp => bp.FileName)
                           .FirstOrDefaultAsync(cancellationToken);

            if (fileName is null)
                throw new KeyNotFoundException("No file attached for this business partner.");

            return fileName;
        }
     
        public async Task<int?> GetMaxCursorId(CancellationToken cancellationToken = default)
        {
            return await _dbContext.BusinessPartners
                      .Select(a => (int?)a.CursorId)
                      .MaxAsync(cancellationToken);
        }
        public async Task<BusinessPartner?> GetByPartnerNumberWithDetailsAsync(
            string partnerId, CancellationToken cancellationToken = default)
        {
            var existing = await _dbContext.BusinessPartners
                   .Include(b => b.Identifications)
                   .Include(b => b.Companies)
                   .Include(b => b.Industries)
                   .FirstOrDefaultAsync(b =>
                       b.PartnerNumber.ToLower().Trim() == partnerId.ToLower().Trim(),
                       cancellationToken);

            return existing;
        }

        public async Task AddAsync(BusinessPartner businessPartner, CancellationToken cancellationToken = default)
        {
            await _dbContext.BusinessPartners .AddAsync(businessPartner, cancellationToken);
        }
        public void ReplaceChildCollections(BusinessPartner existing, BusinessPartner updated)
        {
            _dbContext.BusinessPartnerIdentifications
                .RemoveRange(existing.Identifications);

            _dbContext.BusinessPartnerCompanies
                .RemoveRange(existing.Companies);

            _dbContext.BusinessPartnerIndustries
                .RemoveRange(existing.Industries);

            // Add Identifications
            foreach (var id in updated.Identifications ?? Enumerable.Empty<BusinessPartnerIdentification>())
            {
                var newId = new BusinessPartnerIdentification
                {
                    Id = Guid.CreateVersion7(),
                    PartnerNumber = existing.PartnerNumber,
                    IdentificationType = id.IdentificationType,
                    IdentificationNumber = id.IdentificationNumber,
                    Desc = id.Desc,
                    EntryDate = id.EntryDate,
                    ValidFrom = id.ValidFrom,
                    ValidTo = id.ValidTo
                };

                _dbContext.Entry(newId).State = EntityState.Added;

                existing.Identifications.Add(newId);
            }

            // Add Companies
            foreach (var company in updated.Companies ?? Enumerable.Empty<BusinessPartnerCompany>())
            {
                var newC = new BusinessPartnerCompany
                {
                    PartnerNumber = existing.PartnerNumber,
                    CompanyCode = company.CompanyCode
                };

                _dbContext.Entry(newC).State = EntityState.Added;

                existing.Companies.Add(newC);
            }

            // Add Industries
            foreach (var industry in updated.Industries ?? Enumerable.Empty<BusinessPartnerIndustry>())
            {
                var bI = new BusinessPartnerIndustry
                {
                    PartnerNumber = existing.PartnerNumber,
                    Industry = industry.Industry,
                    IndustryCode = industry.IndustryCode
                };

                _dbContext.Entry(bI).State = EntityState.Added;

                existing.Industries.Add(bI);
            }
        }
        public async Task<BusinessPartner?> GetBusinessPartnerByPartnerNumberAsync(
            string partnerNumber, CancellationToken cancellationToken = default)
        {
            return await _dbContext.BusinessPartners
                .Where(x => x.PartnerNumber.ToLower().Trim() == partnerNumber.ToLower().Trim())
                .FirstOrDefaultAsync(cancellationToken);
        }
        public void UpdateBusinessPartner(
            BusinessPartner businessPartner, CancellationToken cancellationToken = default)
        {
            ChangeBusinessPartner(businessPartner, cancellationToken);
        }

        private void ChangeBusinessPartner
         (BusinessPartner businessPartner, CancellationToken cancellationToken = default)
        {
            _dbContext.BusinessPartners.Update(businessPartner);
        }
        private static string? BuildExpireStatus(DateTime? validTo)
        {
            if (!validTo.HasValue)
                return null;

            var today = DateOnly.FromDateTime(DateTime.Today);
            var validToDate = DateOnly.FromDateTime(validTo.Value);

            var daysLeft = validToDate.DayNumber - today.DayNumber;

            return daysLeft < 0
                ? "Expire"
                : $"{daysLeft} days left";
        }
    }
}