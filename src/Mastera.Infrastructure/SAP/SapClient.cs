using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Mastera.Infrastructure.SAP.Dtos;
using Newtonsoft.Json;

namespace Mastera.Infrastructure.SAP
{
    public class SapSettings
    {
        public string SapUrl { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class SapClient
    {
        private readonly HttpClient _http;
        private readonly SapSettings _settings;

        public SapClient(HttpClient http, IOptions<SapSettings> settings)
        {
            _http = http;
            _settings = settings.Value;
            var byteArray = System.Text.Encoding.ASCII.GetBytes($"{_settings.Username}:{_settings.Password}");
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
        }

        public async Task<SapPageResult<ZbpHeaderDto>> GetPageAsync(
            int skip,
            int top,
            CancellationToken cancellationToken = default)
        {
            var url = _settings.SapUrl
                .Replace("{skip}", skip.ToString())
                .Replace("{top}", top.ToString());

            var res = await _http.GetAsync(url, cancellationToken);
            res.EnsureSuccessStatusCode();

            var content = await res.Content.ReadAsStringAsync(cancellationToken);
            var data = JsonConvert.DeserializeObject<SapODataResponse<ZbpHeaderDto>>(content)!;

            var hasMore = res.Headers.TryGetValues("x-has-more", out var hasMoreValues)
                && hasMoreValues.FirstOrDefault()?.Equals("true", StringComparison.OrdinalIgnoreCase) == true;

            int? totalCount = null;
            if (res.Headers.TryGetValues("x-total-count", out var totalValues) &&
                int.TryParse(totalValues.FirstOrDefault(), out var tc))
            {
                totalCount = tc;
            }

            return new SapPageResult<ZbpHeaderDto>
            {
                Data = data,
                HasMore = hasMore,
                TotalCount = totalCount
            };
        }

    }
}
