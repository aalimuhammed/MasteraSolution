using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP.Dtos
{
    public class ZbpIdDto
    {
        [JsonProperty("__metadata")]
        public SapMetadataDto Metadata { get; set; } = default!;

        [JsonProperty("Partner")]
        public string Partner { get; set; } = string.Empty;

        //[JsonProperty("Bukrs")]
        //public string CompanyCode { get; set; } = string.Empty;

        [JsonProperty("Type")]
        public string IdentificationType { get; set; } = string.Empty;

        [JsonProperty("Idnumber")]
        public string IdentificationNumber { get; set; } = string.Empty;

        [JsonProperty("Desc")]
        public string Desc { get; set; } = string.Empty;

        [JsonProperty("EntryDate")]
        public string? EntryDateRaw { get; set; }

        [JsonProperty("ValidDateFrom")]
        public string ValidFromRaw { get; set; } = string.Empty;

        [JsonProperty("ValidDateTo")]
        public string ValidToRaw { get; set; } = string.Empty;

        [JsonIgnore]
        public DateTime? EntryDate => ParseODataDate(EntryDateRaw);

        [JsonIgnore]
        public DateTime? ValidFrom => ParseODataDate(ValidFromRaw);

        [JsonIgnore]
        public DateTime? ValidTo => ParseODataDate(ValidToRaw);

        private static DateTime? ParseODataDate(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            // expected like: "/Date(1577836800000)/"
            var start = raw.IndexOf("Date(", StringComparison.OrdinalIgnoreCase);
            if (start < 0) return null;
            var open = raw.IndexOf('(', start);
            var close = raw.IndexOf(')', open + 1);
            if (open < 0 || close < 0) return null;
            var num = raw.Substring(open + 1, close - open - 1);
            if (long.TryParse(num, out var ms))
            {
                try
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime;
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }
    }
}