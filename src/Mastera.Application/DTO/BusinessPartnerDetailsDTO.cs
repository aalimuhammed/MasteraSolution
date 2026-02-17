namespace Mastera.Application.DTO
{
    public class BusinessPartnerDetailsDTO
    {
        public string? PartnerNumber { get; set; }
        public string? Class { get; set; }
        public string? Name3 { get; set; }
        public string? BlockReason { get; set; }
        public string? BPGroup { get; set; }
        public string? Telephone1 { get; set; }
        public string? Telephone2 { get; set; }
        public string? FaxNumber { get; set; }
        public string? Address { get; set; }
        public string? TaxStatus { get; set; }
        public string? CommercialTaxId { get; set; }
        public string? TaxId { get; set; }
        public string? VatId { get; set; }
        public DateOnly? TaxIdValidFrom { get; set; }
        public DateOnly? TaxIdValidTo { get; set; }
        public string? TaxIdExpireOn { get; set; }
        public DateOnly? CommercialIdValidFrom { get; set; }
        public DateOnly? CommercialIdValidTo { get; set; }
        public string? CommercialTaxIdExpireOn { get; set; }
        public DateOnly? VatIdValidFrom { get; set; }
        public DateOnly? VatIdValidTo { get; set; }
        public string? VatIdExpireOn { get; set; }
        public string? Status { get; set; }
        public string? Industries { get; set; }
        public string? Companies { get; set; }
    }
}
