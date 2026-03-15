namespace Mastera.Application.DTO;
public class BusinessPartnerExcelDTO
{
    public string? SAPCode { get; set; }
    public string? Name1 { get; set; }
    public string? Name2 { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm1 { get; set; }
    public string? Street {  get; set; }
    public string? Phone1 { get; set; }
    public string? Phone2 { get; set; }
    public string? Class { get; set; }
    public string? Indicator { get; set; }
    public string? BlockReason { get; set; }

    public string? IdentificationType { get; set; }
    public string? IdentificationNumber { get; set; }
    public string? Description { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }

    public string? CompanyCode { get; set; }
    public string? CompanyName { get; set; }

    public string? Industry { get; set; }
}
