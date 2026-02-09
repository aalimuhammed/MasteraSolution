using System;
using System.Collections.Generic;
using System.Text;

namespace Mastera.Application.DTO
{
    public class SearchRequest
    {
        public int pageSize { get; set; } = 10;
        public int? lastCursorId {  get; set; }
        public string? VendorType { get; set; }
        public string? VendorName { get; set; }
        public string? SAPCode { get; set; }
        public string? CommercialId { get; set; }
        public string? IndustryName { get; set; }
        public string? CompanyCode { get; set; }
    }
}
