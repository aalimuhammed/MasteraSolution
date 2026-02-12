using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP.Dtos
{
    public class ZbpIndustryDto
    {

        [JsonProperty("__metadata")]
        public SapMetadataDto Metadata { get; set; } = default!;

        [JsonProperty("Partner")]
        public string Partner { get; set; } = string.Empty;

        [JsonProperty("Industry")]
        public string Industry { get; set; } = string.Empty;

        [JsonProperty("IndCode")]
        public string IndustryCode { get; set; } = string.Empty;
    }
}
