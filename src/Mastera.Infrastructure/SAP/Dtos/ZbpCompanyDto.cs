using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP.Dtos
{
    public class ZbpCompanyDto
    {

        [JsonProperty("__metadata")]
        public SapMetadataDto Metadata { get; set; } = default!;

        [JsonProperty("Partner")]
        public string Partner { get; set; } = string.Empty;

        [JsonProperty("Bukrs")]
        public string CompanyCode { get; set; } = string.Empty;
    }
}
