namespace Mastera.Application.Common
{
    public class PaginatedResult<T>
    {
        public List<T> Items { get; set; }
        public string NextCursor { get; set; }
        public bool HasNextPage { get; set; }
    }
}