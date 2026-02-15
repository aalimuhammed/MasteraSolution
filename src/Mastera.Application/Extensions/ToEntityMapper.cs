using Mastera.Application.DTO;
using Mastera.Domain.Entities;

namespace Mastera.Application.Extensions
{
    public static class DtoToEntityMapper
    {
        public static BusinessPartner ToBusinessEntity(this BusinessPartnerSyncDto dto)
        {
            var bp = new BusinessPartner
            {
                PartnerNumber = dto.PartnerNumber,
                Name1 = dto.Name1,
                Name2 = string.IsNullOrWhiteSpace(dto.Name2) ? null : dto.Name2,
                Name3 = string.IsNullOrWhiteSpace(dto.Name3) ? null : dto.Name3,
                BlockReason = string.IsNullOrWhiteSpace(dto.BlockReason) ? null : dto.BlockReason,
                BusinessGroup = dto.BusinessGroup,
                Indicator = string.IsNullOrWhiteSpace(dto.Indicator) ? null : dto.Indicator,
                Street = string.IsNullOrWhiteSpace(dto.Street) ? null : dto.Street,
                Phone1 = string.IsNullOrWhiteSpace(dto.Telephone1) ? null : dto.Telephone1,
                Phone2 = string.IsNullOrWhiteSpace(dto.Telephone2) ? null : dto.Telephone2,
                Fax = string.IsNullOrWhiteSpace(dto.Fax) ? null : dto.Fax,
                SearchTerm1 = string.IsNullOrWhiteSpace(dto.SearchTerm1) ? null : dto.SearchTerm1,
                SearchTerm2 = string.IsNullOrWhiteSpace(dto.SearchTerm2) ? null : dto.SearchTerm2,
                TaxStatus = string.IsNullOrWhiteSpace(dto.TaxStatus) ? null : dto.TaxStatus,
                Status = string.IsNullOrWhiteSpace(dto.Status) ? null : dto.Status,
                Class = string.IsNullOrWhiteSpace(dto.Class) ? null : dto.Class

            };


            foreach (var id in dto.Identifications ?? Enumerable.Empty<BusinessPartnerIdentificationDto>())
            {
                bp.Identifications.Add(new BusinessPartnerIdentification
                {
                    PartnerNumber = id.PartnerNumber,
                    IdentificationType = id.IdentificationType,
                    IdentificationNumber = id.IdentificationNumber,
                    Desc = string.IsNullOrWhiteSpace(id.Description) ? null : id.Description,
                    EntryDate = ParseODataDate(id.EntryDate),
                    ValidFrom = ParseODataDate(id.ValidFrom),
                    ValidTo = ParseODataDate(id.ValidTo)
                });
            }

            foreach (var id in dto.Companies ?? Enumerable.Empty<BusinessPartnerCompanyDto>())
            {
                bp.Companies.Add(new BusinessPartnerCompany
                {
                    PartnerNumber = id.PartnerNumber,
                    CompanyCode = id.CompanyCode
                });
            }

            foreach (var id in dto.Industries ?? Enumerable.Empty<BusinessPartnerIndustryDto>())
            {
                bp.Industries.Add(new BusinessPartnerIndustry
                {
                    PartnerNumber = id.PartnerNumber,
                    Industry = id.Industry,
                    IndustryCode = id.IndustryCode
                });
            }

            return bp;
        }

        private static DateTime? ParseODataDate(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            var start = raw.IndexOf("Date(", StringComparison.OrdinalIgnoreCase);
            if (start < 0) return null;
            var open = raw.IndexOf('(', start);
            var close = raw.IndexOf(')', open + 1);
            if (open < 0 || close < 0) return null;
            var num = raw.Substring(open + 1, close - open - 1);
            if (long.TryParse(num, out var ms))
            {
                try
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime;
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }
    }
}
