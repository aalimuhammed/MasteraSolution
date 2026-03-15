using Mastera.Application.Abstraction;
using Mastera.Infrastructure.Setting;
using Microsoft.Extensions.Options;

namespace Mastera.Infrastructure.Services
{
    internal sealed class URLServices : IURLServices
    {
        private readonly URLS _urls;
        public URLServices(IOptions<URLS> options)
        {
            _urls = options.Value;
        }

        public string GetLocalUrl()
        {
            return _urls.LocalUrl;
        }

        public string GetProductionUrl()
        {
            return _urls.ProductionUrl;
        }

        public string GetStagingUrl()
        {
            return _urls.StagingUrl;
        }
    }
}