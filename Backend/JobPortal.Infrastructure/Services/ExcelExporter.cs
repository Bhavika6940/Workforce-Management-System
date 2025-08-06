using ClosedXML.Excel;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Logging;

namespace JobPortal.Infrastructure.Services
{
    public class ExcelExporter : IExcelExporter
    {
        private readonly ILogger<ExcelExporter> _logger;

        public ExcelExporter(ILogger<ExcelExporter> logger) 
        {
            _logger = logger;
        } 

        public byte[] ExportToExcel<T>(List<T> data, string sheetName, Dictionary<string, Func<T, object>> columnMappings)
        {
            _logger.LogInformation("Export to excel method called.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            int col = 1;
            foreach(var header in columnMappings.Keys)
            {
                var cell = worksheet.Cell(1, col++);
                cell.Value = header;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.OutsideBorderColor = XLColor.Black;
            }

            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                col = 1;
                foreach (var selector in columnMappings.Values)
                {
                    worksheet.Cell(i+2, col++).SetValue(selector(item)?.ToString() ?? string.Empty);
                }
            }

            //Save workbook
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            _logger.LogInformation("Save workbook called in excel report.");
            return stream.ToArray();
        }
    }
}
