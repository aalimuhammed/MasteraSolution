using Mastera.Infrastructure.SAP.Dtos;

namespace Mastera.Infrastructure.SAP
{
    public class SapPageResult<T>
    {
        public SapODataResponse<T> Data { get; set; } = default!;
        public bool HasMore { get; set; }
        public int? TotalCount { get; set; }
    }
}