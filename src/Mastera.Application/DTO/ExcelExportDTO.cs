namespace Mastera.Application.DTO
{
    public class ExcelExportDTO
    {
        public string? VendorName { get; set; }
        public string? SAPCode { get; set; }
        public string? TaxId { get; set; }
        public string? IndustryName { get; set; }
        public string? CompanyCode { get; set; }
        public string? Industry { get; set; }
        public bool? BlockedOnly { get; set; }
    }
}
