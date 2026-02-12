using Mastera.Domain.Entities;
using Mastera.Infrastructure.SAP.Dtos;

namespace Mastera.Infrastructure.SAP.Mapping
{
    public static class DtoToEntityMapper
    {
        public static BusinessPartner ToEntity(this ZbpHeaderDto dto)
        {
            var bp = new BusinessPartner
            {
                PartnerNumber = dto.Partner,
                Name1 = dto.Name1,
                Name2 = string.IsNullOrWhiteSpace(dto.Name2) ? null : dto.Name2,
                Name3 = string.IsNullOrWhiteSpace(dto.Name3) ? null : dto.Name3,
                BlockReason = string.IsNullOrWhiteSpace(dto.BlocReason) ? null : dto.BlocReason,
                BusinessGroup = dto.BusinessPartnerGroup,
                Indicator = string.IsNullOrWhiteSpace(dto.Indicator) ? null : dto.Indicator,
                Street = string.IsNullOrWhiteSpace(dto.Street) ? null : dto.Street,
                Phone1 = string.IsNullOrWhiteSpace(dto.Telephone1) ? null : dto.Telephone1,
                Phone2 = string.IsNullOrWhiteSpace(dto.Telephone2) ? null : dto.Telephone2,
                Fax = string.IsNullOrWhiteSpace(dto.Fax) ? null : dto.Fax,
                SearchTerm1 = string.IsNullOrWhiteSpace(dto.SortField1) ? null : dto.SortField1,
                SearchTerm2 = string.IsNullOrWhiteSpace(dto.SortField2) ? null : dto.SortField2,
                TaxStatus = string.IsNullOrWhiteSpace(dto.TaxStatus) ? null : dto.TaxStatus,
                Status = string.IsNullOrWhiteSpace(dto.Status) ? null : dto.Status,
                Class = string.IsNullOrWhiteSpace(dto.Class) ? null : dto.Class

            };


            foreach (var id in dto.Identifications?.Results ?? Enumerable.Empty<ZbpIdDto>())
            {
                bp.Identifications.Add(new BusinessPartnerIdentification
                {
                    PartnerNumber = id.Partner,
                    IdentificationType = id.IdentificationType,
                    IdentificationNumber = id.IdentificationNumber,
                    Desc = string.IsNullOrWhiteSpace(id.Desc) ? null : id.Desc,
                    EntryDate = id.EntryDate,
                    ValidFrom = id.ValidFrom,
                    ValidTo = id.ValidTo
                });
            }

            foreach (var id in dto.Companies?.Results ?? Enumerable.Empty<ZbpCompanyDto>())
            {
                bp.Companies.Add(new BusinessPartnerCompany
                {
                    PartnerNumber = id.Partner,
                    CompanyCode = id.CompanyCode
                });
            }

            foreach (var id in dto.Industries?.Results ?? Enumerable.Empty<ZbpIndustryDto>())
            {
                bp.Industries.Add(new BusinessPartnerIndustry
                {
                    PartnerNumber = id.Partner,
                    Industry = id.Industry,
                    IndustryCode = id.IndustryCode
                });
            }

            return bp;
        }
    }
}
