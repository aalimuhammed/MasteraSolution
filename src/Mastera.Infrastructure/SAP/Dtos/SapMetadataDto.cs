using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP.Dtos
{
    public class SapMetadataDto
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("uri")]
        public string Uri { get; set; } = string.Empty;

        [JsonProperty("type")]
        public string Type { get; set; } = string.Empty;
    }
}