using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP.Dtos
{
    public class SapODataResponse<T>
    {
        [JsonProperty("d")]
        public SapODataResult<T> Data { get; set; } = default!;
    }
    public class SapODataResult<T>
    {
        [JsonProperty("results")]
        public List<T> Results { get; set; } = new();
    }
}