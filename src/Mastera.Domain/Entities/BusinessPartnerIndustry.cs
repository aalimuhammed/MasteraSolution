using Mastera.Domain.Base;

namespace Mastera.Domain.Entities
{
    public class BusinessPartnerIndustry : BaseEntity
    {
        public string PartnerNumber { get; set; } = string.Empty;
        public string IndustryCode { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
    }
}
