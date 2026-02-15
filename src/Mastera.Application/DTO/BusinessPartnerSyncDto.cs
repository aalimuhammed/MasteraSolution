using Newtonsoft.Json;

namespace Mastera.Application.DTO
{
    public class BusinessPartnerSyncDto
    {
        [JsonProperty("Partner")]
        public string PartnerNumber { get; set; } = string.Empty;
        
        [JsonProperty("NameOrg1")]
        public string Name1 { get; set; } = string.Empty;
        
        [JsonProperty("NameOrg2")]
        public string? Name2 { get; set; }
        
        [JsonProperty("NameOrg3")]
        public string? Name3 { get; set; }

        [JsonProperty("TitleLet")]
        public string? BlockReason { get; set; }

        [JsonProperty("BuGroup")]
        public string BusinessGroup { get; set; } = string.Empty;
        
        [JsonProperty("Telf1")]
        public string? Telephone1 { get; set; }
        
        [JsonProperty("Telf2")]
        public string? Telephone2 { get; set; }
        
        [JsonProperty("Telfx")]
        public string? Fax { get; set; }

        [JsonProperty("Ind")]
        public string? Indicator { get; set; }

        [JsonProperty("Stras")]
        public string? Street { get; set; }


        [JsonProperty("TaxStat")]
        public string? TaxStatus { get; set; }
        
        [JsonProperty("Status")]
        public string? Status { get; set; }

        [JsonProperty("Bpkind")]
        public string? Class { get; set; }

        [JsonProperty("BuSort1")]
        public string? SearchTerm1 { get; set; } = string.Empty;
        
        [JsonProperty("BuSort2")]
        public string? SearchTerm2 { get; set; } = string.Empty;
        
        [JsonProperty("ZBP_IDSSET")]
        public List<BusinessPartnerIdentificationDto> Identifications { get; set; } = new();

        [JsonProperty("ZBP_COMPANYSET")]
        public List<BusinessPartnerCompanyDto> Companies { get; set; } = new();

        [JsonProperty("ZBP_INDUSTRYSET")]
        public List<BusinessPartnerIndustryDto> Industries { get; set; } = new();
    }

    public class BusinessPartnerIdentificationDto
    {
        [JsonProperty("Partner")]
        public string PartnerNumber { get; set; } = string.Empty;
        
        [JsonProperty("Type")]
        public string IdentificationType { get; set; } = string.Empty;

        [JsonProperty("Idnumber")]
        public string IdentificationNumber { get; set; } = string.Empty;

        [JsonProperty("Desc")]
        public string Description { get; set; } = string.Empty;


        [JsonProperty("EntryDate")]
        public string? EntryDate { get; set; }
        
        [JsonProperty("ValidDateFrom")]
        public string? ValidFrom { get; set; }
        
        [JsonProperty("ValidDateTo")]
        public string? ValidTo { get; set; }
    }

    public class BusinessPartnerCompanyDto
    {
        [JsonProperty("Partner")]
        public string PartnerNumber { get; set; } = string.Empty;

        [JsonProperty("Bukrs")]
        public string CompanyCode { get; set; } = string.Empty;
    }

    public class BusinessPartnerIndustryDto
    {
        [JsonProperty("Partner")]
        public string PartnerNumber { get; set;  } = string.Empty;
        
        [JsonProperty("Industry")]
        public string Industry { get; set; } = string.Empty;
        
        [JsonProperty("IndCode")]
        public string IndustryCode { get; set; } = string.Empty;
    }
}
