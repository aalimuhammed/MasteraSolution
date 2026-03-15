using ClosedXML.Excel;
using Mastera.Application.Abstraction;
using Mastera.Application.DTO;

namespace Mastera.Infrastructure.Services
{
    internal sealed class ExcelExportService : IExcelExportService
    {
        public byte[] ExportToExcelAsync(IEnumerable<BusinessPartnerExcelDTO> data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("BusinessPartner");

            worksheet.Cell(1, 1).InsertTable(data);

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}
