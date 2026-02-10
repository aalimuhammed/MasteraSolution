using Microsoft.AspNetCore.Http;

namespace Mastera.Application.DTO
{
    public class BusinessPartnerUploadFileDTO
    {
        public Guid BusinessPartnerId { get; set; }
        public IFormFile Attachments { get; set; } = null!;
    }
}