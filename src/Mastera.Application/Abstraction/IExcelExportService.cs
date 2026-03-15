using Mastera.Application.DTO;

namespace Mastera.Application.Abstraction;
public interface IExcelExportService
{
    byte[] ExportToExcelAsync(IEnumerable<BusinessPartnerExcelDTO> data);
}