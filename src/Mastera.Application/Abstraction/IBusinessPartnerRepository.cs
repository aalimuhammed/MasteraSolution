using Mastera.Application.Common;
using Mastera.Application.DTO;
using Mastera.Domain.Entities;

namespace Mastera.Application.Abstraction
{
    public interface IBusinessPartnerRepository
    {
        Task<PaginatedResult<BusinessPartner>> GetPaginatedBusinessPartners(
        SearchRequest searchRequest,
        CancellationToken cancellationToken = default);

        Task<List<BusinessPartnerExcelDTO>> GenerateExcelForBusinessPartners(
            ExcelExportDTO excelExportDTO, CancellationToken cancellationToken = default);

        Task<BusinessPartnerDetailsDTO> GetBusinessPartnerDetailsById
            (Guid id, CancellationToken cancellationToken = default);

        Task<bool> UploadFileAsync(string fileName, BusinessPartnerUploadFileDTO dto,
            CancellationToken cancellationToken = default);

        Task<string> GetUploadedFile(Guid businessPartnerId,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateExisitingFileAsync(string fileName, BusinessPartnerUploadFileDTO dto,
            CancellationToken cancellationToken = default);

        Task<int?> GetMaxCursorId(CancellationToken cancellationToken = default);

        Task AddAsync(BusinessPartner businessPartner, CancellationToken cancellationToken = default);

        Task<BusinessPartner?> GetByPartnerNumberWithDetailsAsync
            (string partnerId, CancellationToken cancellationToken = default);

        void ReplaceChildCollections(BusinessPartner existing, BusinessPartner updated);

        Task<BusinessPartner?> GetBusinessPartnerByPartnerNumberAsync
            (string partnerNumber, CancellationToken cancellationToken = default);

        Task<CountDTO> GetNumbersOfVendorsBasedOnCompanyStatusAndCategoryAsync(
            string companyCode,
            string category,
            string status,
            CancellationToken cancellationToken = default);

        void UpdateBusinessPartner(BusinessPartner businessPartner, CancellationToken cancellationToken = default);

        Task<BusinessPartner> GetBusinessPartnerByTaxId
                (string taxId, CancellationToken cancellationToken = default);

        bool UploadFileForBusinessPartner(
            string fileName, 
            BusinessPartner businessPartner,
            CancellationToken cancellationToken = default);

        Task<ExpiredCountLastHundredDaysDTO> GetExpiringInNextHundredDaysAsync(
            CancellationToken cancellationToken = default);

        Task<List<BusinessPartnerExpiringSoonDto>> GetBusinessPartnerExpiringSoonAsync(
            CancellationToken cancellationToken = default);
    }
}