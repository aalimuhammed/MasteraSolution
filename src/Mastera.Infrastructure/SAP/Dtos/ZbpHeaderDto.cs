using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP.Dtos
{
    public class ZbpHeaderDto
    {
        [JsonProperty("__metadata")]
        public SapMetadataDto Metadata { get; set; } = default!;

        [JsonProperty("Partner")]
        public string Partner { get; set; } = string.Empty;

        [JsonProperty("Bukrs")]
        public string CompanyCode { get; set; } = string.Empty;

        [JsonProperty("BuSort1")]
        public string SortField1 { get; set; } = string.Empty;

        [JsonProperty("BuSort2")]
        public string SortField2 { get; set; } = string.Empty;

        [JsonProperty("NameOrg1")]
        public string Name1 { get; set; } = string.Empty;

        [JsonProperty("NameOrg2")]
        public string? Name2 { get; set; }

        [JsonProperty("NameOrg3")]
        public string? Name3 { get; set; }

        [JsonProperty("TitleLet")]
        public string? BlocReason { get; set; }

        [JsonProperty("BuGroup")]
        public string BusinessPartnerGroup { get; set; } = string.Empty;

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

        [JsonProperty("ZBP_IDSSET")]
        public SapODataResult<ZbpIdDto> Identifications { get; set; } = new();

        [JsonProperty("ZBP_COMPANYSET")]
        public SapODataResult<ZbpCompanyDto> Companies { get; set; } = new();

        [JsonProperty("ZBP_INDUSTRYSET")]
        public SapODataResult<ZbpIndustryDto> Industries { get; set; } = new();
    }
}