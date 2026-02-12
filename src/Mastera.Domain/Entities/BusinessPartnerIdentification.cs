using Mastera.Domain.Base;

namespace Mastera.Domain.Entities
{
    public class BusinessPartnerIdentification : BaseEntity
    {
        public string PartnerNumber { get; set; } = string.Empty;
       // public string CompanyCode { get; set; } = string.Empty;
        public string IdentificationType { get; set; } = string.Empty;
        public string IdentificationNumber { get; set; } = string.Empty;
        public string? Desc { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}