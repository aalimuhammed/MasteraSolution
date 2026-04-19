using Mastera.Application.DTO;

namespace Mastera.Application.Abstraction;
public interface IExcelExportService
{
    Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data) where T : class;
}