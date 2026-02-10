namespace Mastera.Application.DTO
{
    public class BusinessHeaderDTO
    {
        public Guid Id { get; set; }
        public string? BPSAPCode { get; set; }
        public string? CompanyCode { get; set; }
        public string? Name1 { get; set; }
        public string? Name2 { get; set; }
        public string? SearchTerm1 { get; set; }
        public string? SearchTerm2 { get; set; }
        public string? Type { get; set; }
        public string? Status { get; set; }
        public bool IsFileAttached { get; set; }
    }
}