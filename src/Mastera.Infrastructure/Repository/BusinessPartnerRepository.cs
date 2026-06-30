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
                                i.IdentificationType.ToUpper() == "CR ID")
                            .Select(i => i.IdentificationNumber)
                            .FirstOrDefault(),

                        TaxIdValidFrom = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "TAX ID" &&
                                i.ValidFrom != null)
                            .OrderBy(i => i.ValidFrom)
                            .Select(i => i.ValidFrom)
                            .FirstOrDefault(),

                        TaxIdValidTo = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "TAX ID" &&
                                i.ValidTo != null)
                            .OrderByDescending(i => i.ValidTo)
                            .Select(i => i.ValidTo)
                            .FirstOrDefault(),

                        CommercialIdValidFrom = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "CR ID" &&
                                i.ValidFrom != null)
                            .OrderBy(i => i.ValidFrom)
                            .Select(i => i.ValidFrom)
                            .FirstOrDefault(),

                        CommercialIdValidTo = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "CR ID" &&
                                i.ValidTo != null)
                            .OrderByDescending(i => i.ValidTo)
                            .Select(i => i.ValidTo)
                            .FirstOrDefault(),

                        VatId = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "VAT ID")
                            .Select(i => i.IdentificationNumber)
                            .FirstOrDefault(),

                        VatIdValidFrom = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "VAT ID" &&
                                i.ValidFrom != null)
                            .OrderBy(i => i.ValidFrom)
                            .Select(i => i.ValidFrom)
                            .FirstOrDefault(),

                        VatIdValidTo = bp.Identifications
                            .Where(i =>
                                i.IdentificationType.ToUpper() == "VAT ID" &&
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
                var vendorName = searchRequest.VendorName.ToLower();

                query = query.Where(a =>
                    a.Name1.ToLower().Contains(vendorName) ||
                    a.Name2.ToLower().Contains(vendorName)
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

            businessPartner!.FileName = fileName;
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
            await _dbContext.BusinessPartners.AddAsync(businessPartner, cancellationToken);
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
        public async Task<List<BusinessPartnerExcelDTO>> GenerateExcelForBusinessPartners
            (ExcelExportDTO searchRequest, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.BusinessPartners
                      .AsNoTracking()
                      .AsQueryable();

            // Basic filters
            if (!string.IsNullOrWhiteSpace(searchRequest.IndustryName))
            {
                query = query.Where(bp => bp.Indicator == searchRequest.IndustryName);
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.VendorName))
            {
                query = query.Where(bp =>
                    bp.Name1 == searchRequest.VendorName ||
                    bp.Name2 == searchRequest.VendorName);
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.SAPCode))
            {
                query = query.Where(bp => bp.PartnerNumber == searchRequest.SAPCode);
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.TaxId))
            {
                query = query.Where(bp => bp.SearchTerm1 == searchRequest.TaxId);
            }

            if (searchRequest.BlockedOnly == true)
            {
                query = query.Where(bp => bp.Status == "Blocked");
            }

            // Navigation filters (existence)
            if (!string.IsNullOrWhiteSpace(searchRequest.CompanyCode))
            {
                var companyCode = searchRequest.CompanyCode.Trim();

                query = query.Where(bp =>
                    bp.Companies.Any(c => c.CompanyCode == companyCode));
            }

            if (!string.IsNullOrWhiteSpace(searchRequest.Industry))
            {
                var industryCode = searchRequest.Industry.Trim();

                query = query.Where(bp =>
                    bp.Industries.Any(i => i.IndustryCode == industryCode));
            }

            var excelRows = await query
                .OrderBy(bp => bp.CursorId)

                // Company join with filter
                .SelectMany(bp =>
                    bp.Companies
                        .Where(c => string.IsNullOrEmpty(searchRequest.CompanyCode)
                                    || c.CompanyCode == searchRequest.CompanyCode)
                        .DefaultIfEmpty(),
                    (bp, comp) => new { bp, comp })

                // Industry join with filter
                .SelectMany(x =>
                    x.bp.Industries
                        .Where(i => string.IsNullOrEmpty(searchRequest.Industry)
                                    || i.IndustryCode == searchRequest.Industry)
                        .DefaultIfEmpty(),
                    (x, ind) => new { x.bp, x.comp, ind })

                // Identification join
                .SelectMany(x =>
                    x.bp.Identifications.DefaultIfEmpty(),
                    (x, id) => new BusinessPartnerExcelDTO
                    {
                        SAPCode = x.bp.PartnerNumber,
                        Name1 = x.bp.Name1,
                        Name2 = x.bp.Name2,
                        SearchTerm1 = x.bp.SearchTerm1,
                        BlockReason = x.bp.BlockReason,
                        Street = x.bp.Street,
                        Phone1 = x.bp.Phone1,
                        Phone2 = x.bp.Phone2,
                        Class = x.bp.Class,
                        Indicator = x.bp.Indicator,
                        Status = x.bp.Status,

                        IdentificationType = id != null ? id.IdentificationType : null,
                        IdentificationNumber = id != null ? id.IdentificationNumber : null,
                        Description = id != null ? id.Desc : null,
                        ValidFrom = id != null ? id.ValidFrom : null,
                        ValidTo = id != null ? id.ValidTo : null,

                        CompanyCode = x.comp != null ? x.comp.CompanyCode : null,
                        CompanyName = x.comp != null ? GetCompanyName(x.comp.CompanyCode) : null,

                        Industry = x.ind != null ? x.ind.Industry : null
                    })
                .ToListAsync(cancellationToken);

            return excelRows;
        }

        public async Task<BusinessPartner?> GetBusinessPartnerByTaxId(string taxId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(taxId))
                return null;

            var normalizedTaxId = taxId.Trim().ToLower();

            return await _dbContext.BusinessPartners
                .FirstOrDefaultAsync(bp =>
                    bp.SearchTerm1 != null &&
                    bp.SearchTerm1.ToLower() == normalizedTaxId &&
                    !bp.IsFileAttached,
                    cancellationToken);
        }

        public bool UploadFileForBusinessPartner(
            string fileName,
            BusinessPartner businessPartner,
            CancellationToken cancellationToken = default)
        {
            businessPartner.FileName = fileName;
            businessPartner.IsFileAttached = true;
            ChangeBusinessPartner(businessPartner, cancellationToken);
            return true;
        }
        public async Task<CountDTO> GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryAsync(
            string? companyCode,
            string? category,
            string? status,
            CancellationToken cancellationToken = default)
        {
            var baseQuery = _dbContext.BusinessPartners.AsQueryable();

            if (!string.IsNullOrWhiteSpace(companyCode))
            {
                baseQuery = baseQuery.Where(x => x.Companies.Any(c =>
                    c.CompanyCode != null &&
                    c.CompanyCode.Trim().ToLower() == companyCode.Trim().ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                baseQuery = baseQuery.Where(x => x.Industries.Any(i =>
                    i.IndustryCode != null &&
                    i.IndustryCode.Trim().ToLower() == category.Trim().ToLower()));
            }

            var companyCodeQuery = baseQuery;
            var categoryQuery = baseQuery;

            var blockedQuery = baseQuery.Where(x => x.Status != null &&
                                                     x.Status.Trim().ToLower() == "blocked");

            var activeQuery = baseQuery.Where(x => x.Status != null &&
                                                    x.Status.Trim().ToLower() == "active");


            var countByCompanyCode = await companyCodeQuery.CountAsync(cancellationToken);
            var countByCategory = await categoryQuery.CountAsync(cancellationToken);
            var countByBlockedStatus = await blockedQuery.CountAsync(cancellationToken);
            var countByActiveStatus = await activeQuery.CountAsync(cancellationToken);

            return new CountDTO
            {
                CountByCompanyCode = countByCompanyCode,
                CountByCategory = countByCategory,
                CountByBlockedStatus = countByBlockedStatus,
                CountByActiveStatus = countByActiveStatus
            };
        }
        public async Task<ExpiredCountLastHundredDaysDTO> GetExpiringInNextHundredDaysAsync(
            CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var toDate = today.AddDays(100);

            var data = await _dbContext.BusinessPartners
                .Include(bp => bp.Identifications)
                .ToListAsync(cancellationToken);

            var result = new ExpiredCountLastHundredDaysDTO
            {
                CommercialExpiredCount = data.Count(bp =>
                    bp.Identifications.Any(i =>
                        i.IdentificationType.ToUpper() == "CR ID" &&
                        i.ValidTo != null &&
                        DateOnly.FromDateTime(i.ValidTo.Value) >= today &&
                        DateOnly.FromDateTime(i.ValidTo.Value) <= toDate)),

                TaxIdExpiredCount = data.Count(bp =>
                    bp.Identifications.Any(i =>
                        i.IdentificationType.ToUpper() == "TAX ID" &&
                        i.ValidTo != null &&
                        DateOnly.FromDateTime(i.ValidTo.Value) >= today &&
                        DateOnly.FromDateTime(i.ValidTo.Value) <= toDate)),

                VATExpiredCount = data.Count(bp =>
                    bp.Identifications.Any(i =>
                        i.IdentificationType.ToUpper() == "VAT ID" &&
                        i.ValidTo != null &&
                        DateOnly.FromDateTime(i.ValidTo.Value) >= today &&
                        DateOnly.FromDateTime(i.ValidTo.Value) <= toDate))
            };

            return result;
        }

        public async Task<List<BusinessPartnerExpiringSoonDto>> GetBusinessPartnerExpiringSoonAsync(
            CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var toDate = today.AddDays(100);

            var data = await _dbContext.BusinessPartners
                .Include(bp => bp.Identifications)
                .ToListAsync(cancellationToken);

            var result = data
                    .SelectMany(bp => bp.Identifications
                        .Where(i =>
                            i.ValidTo != null &&
                            DateOnly.FromDateTime(i.ValidTo.Value) >= today &&
                            DateOnly.FromDateTime(i.ValidTo.Value) <= toDate)
                        .Select(i => new BusinessPartnerExpiringSoonDto
                        {
                            Name = bp.Name1,
                            SapCode = bp.PartnerNumber,
                            IdentificationType = i.IdentificationType,
                            ExpireOn = BuildExpireStatus(i.ValidTo)!
                        }))
                    .ToList();

            return result;
        }
        private static string GetCompanyName(string companyCode)
        {
            return companyCode != null && CompanyMap.TryGetValue(companyCode, out var name)
                ? name
                : "Unknown Company";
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

        private static readonly Dictionary<string, string> CompanyMap = new()
        {
                { "B100", "Wajhat Advanced Arch." },
                { "B200", "Fit Interiors" },
                { "B300", "Engineering New Cities Co" },
                { "B400", "Edge Eng for specialized" },
                { "BH01", "SIAC H.for Build Mat&Supp" },
                { "C100", "SIAC Construction" },
                { "C101", "Qatar Branch" },
                { "C102", "Yemen Branch" },
                { "C103", "SIAC International Contra" },
                { "C104", "SIAC Solutions" },
                { "C200", "Edge Construction & Indus" },
                { "C300", "STEEL TEC - Enginerring" },
                { "C400", "Integrated Real Estate De" },
                { "CH01", "SIAC Holding for Eng&Cons" },
                { "D100", "Pyramids Development Indu" },
                { "D200", "Pyramids Zona Franca Egyp" },
                { "D300", "Polaris International Ind" },
                { "D400", "Bonyan For Investment & D" },
                { "D500", "Group Real Estate Develop" },
                { "D600", "Gulf of Suez Development" },
                { "D700", "Siac Assets & Facilities" },
                { "D710", "Siac Facilities Managemen" },
                { "D800", "SIAC Developments" },
                { "DH01", "SIAC H.for Develop&Manage" },
                { "K300", "Tripple Ten Company" },
                { "SIAC", "SIAC H.for Fi.Investments" }
          };
    }
}