using Mastera.Domain.Base;

namespace Mastera.Domain.Entities
{
    public class BusinessPartner : BaseEntity
    {
        // === Keys ===
        public string PartnerNumber { get; set; } = string.Empty;
        //public string CompanyCode { get; set; } = string.Empty;

        // === Names ===
        public string Name1 { get; set; } = string.Empty;
        public string? Name2 { get; set; } = string.Empty;
        public string? Name3 { get; set; } = string.Empty;

        // === Classification ===
        public string? BlockReason { get; set; } = string.Empty;
        public string BusinessGroup { get; set; } = string.Empty;
        public string? Indicator { get; set; } = string.Empty;
        public string? Class { get; set; } = string.Empty;

        // === Address ===
        public string? Street { get; set; } = string.Empty;
        // === Contact ===
        public string? Phone1 { get; set; } = string.Empty;
        public string? Phone2 { get; set; } = string.Empty;
        public string? Fax { get; set; } = string.Empty;

        // Cursor for incremental imports
        public int CursorId { get; set; }
        public string? FileName { get; set; } = string.Empty;
        public string? SearchTerm1 { get; set; } = string.Empty;
        public string? SearchTerm2 { get;set; } = string.Empty;
        public string? TaxStatus { get; set; } = string.Empty;
        public string? Status { get; set; } = string.Empty;
        public bool IsFileAttached { get; set; } = false;
        public bool IsInsertedFromSAP { get; set; } = false;
        public bool IsUpdatedFromSAP { get; set; } = false ;
        // === Navigation ===
        public List<BusinessPartnerIdentification> Identifications { get; set; } = new();
        public List<BusinessPartnerCompany> Companies { get; set; } = new();
        public List<BusinessPartnerIndustry> Industries { get; set; } = new();
    }
}