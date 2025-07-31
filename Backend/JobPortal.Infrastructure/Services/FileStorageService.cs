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

            //Get directory and file path
            var uploadsRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "uploads", subFolder);
            if (!Directory.Exists(uploadsRoot))
                Directory.CreateDirectory(uploadsRoot);

            var fileName = file.FileName;
            var extension = Path.GetExtension(fileName);
            
            //Create a file name with new guid and get the file extension 
            var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);
            var filePath = Path.Combine(uploadsRoot, newFileName);
            
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return new FileResponseDto
            {
                FileName = newFileName,
                FilePath = filePath,
                ContentType = file.ContentType,
                FileType = subFolder,
            };
        }
    }
}
