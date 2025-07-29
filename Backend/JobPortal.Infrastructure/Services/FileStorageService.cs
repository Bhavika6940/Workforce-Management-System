using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace JobPortal.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly ILogger<FileStorageService> _logger;
        public FileStorageService(ILogger<FileStorageService> logger) 
        {
            _logger = logger;
        }

        public async Task<FileResponseDto> SaveFileAsync(IFormFile file, string subFolder)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("file uploaded cannot be emty or null.");
            }
            var fileName = file.FileName;
            var extension = Path.GetExtension(fileName);

            var uploadsRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "uploads", subFolder);
            if (!Directory.Exists(uploadsRoot))
                Directory.CreateDirectory(uploadsRoot);

            var filepath = Path.Combine(uploadsRoot, Guid.NewGuid().ToString() + Path.GetExtension(fileName));
            using var stream = new FileStream(filepath, FileMode.Create);
            await file.CopyToAsync(stream);
            var relativePath = Path.Combine("uploads", subFolder, fileName).Replace("\\", "/");

            return new FileResponseDto
            {
                FileName = fileName,
                FilePath = relativePath,
                ContentType = file.ContentType,
                FileType = subFolder,
            };
        }

    }
}
