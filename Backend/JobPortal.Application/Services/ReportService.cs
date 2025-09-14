using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.DTOs.Reports;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly ILogger<ReportService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IExcelExporter _excelExporter;
        public ReportService(ILogger<ReportService> logger, IUnitOfWork uow, IExcelExporter excelExporter) 
        {
            _logger = logger;
            _uow = uow;
            _excelExporter = excelExporter;
        }

        public async Task<Result<FileResponseDto>> GenerateOpenJobPositionsExcelAsync()
        {
            var jobs = await _uow.Reports.OpenPositionJobsAsync();
            var columnMappings = new Dictionary<string, Func<OpenJobPositionReportDto, object>>()
            {
                {"Job Code", x => x.JobCode},
                {"Title", x => x.Title},
                {"Department", x => x.Department},
                {"Location", x => x.Location},
                {"Last Updated On", x => x.ModifiedOn.ToString("yyyy-MM-dd")}
            };

            var file = _excelExporter.ExportToExcel(jobs, "Open Jobs", columnMappings);
            var fileName = $"OpenJobs_{DateTime.Now:yyyyHHmmss}.xlsx";

            var result = new FileResponseDto
            {
                Content = file,
                FileName = fileName,
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                FileType = ".xlsx",
            };

            if (result.Content == null)
            {
                _logger.LogWarning("Error occurred while generating open job position report file.");
                return Result<FileResponseDto>.Fail("Error occurred while generating open job position report file");
            }

            return Result<FileResponseDto>.Success(result, "File fetched successfully.");
        }
    }
}
