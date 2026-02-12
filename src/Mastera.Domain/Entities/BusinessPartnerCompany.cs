using Mastera.Domain.Base;

namespace Mastera.Domain.Entities
{
    public class BusinessPartnerCompany : BaseEntity
    {
        public string PartnerNumber { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
    }
}