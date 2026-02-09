using System;
using System.Collections.Generic;
using System.Text;

namespace Mastera.Application.DTO
{
    public class BusinessPartnerUploadFileDTO
    {
        public Guid BusinessPartnerId { get; set; }
        public string FileName { get; set; }
    }
}
