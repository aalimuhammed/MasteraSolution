using ClosedXML.Excel;
using Mastera.Application.Abstraction;

namespace Mastera.Infrastructure.Services
{
    internal sealed class ExcelExportService : IExcelExportService
    {
        public async Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data) where T : class
        {
            if (data == null || !data.Any())
                return Array.Empty<byte>();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(typeof(T).Name);

            worksheet.Cell(1, 1).InsertTable(data);
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            await Task.Run(() => workbook.SaveAs(stream));

            return stream.ToArray();
        }
    }
}