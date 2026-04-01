namespace Mastera.Application.DTO
{
    public class CountDTO
    {
        public int CountByCompanyCode { get; set; }
        public int CountByCategory { get; set; }
        public int CountByBlockedStatus { get; set; }
        public int CountByActiveStatus { get; set; }
    }
}