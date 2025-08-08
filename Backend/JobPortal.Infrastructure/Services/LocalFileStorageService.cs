using HeyRed.Mime;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Infrastructure.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobPortal.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly ILogger<LocalFileStorageService> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly FileStorageSettings _settings;
        public LocalFileStorageService(ILogger<LocalFileStorageService> logger, IWebHostEnvironment env,
            IOptions<FileStorageSettings> options) 
        {
            _logger = logger;
            _env = env;
            _settings = options.Value;
        }

        public async Task<FileResponseDto> GetFileAsync(string fileName, string filePath)
        {
            if (!File.Exists(filePath))
            {
                _logger.LogError("File not found at the path : " + filePath);
                throw new FileNotFoundException("File not found at the path : " + filePath);
            }

            var content = await System.IO.File.ReadAllBytesAsync(filePath);
            var extension = Path.GetExtension(fileName);
            return new FileResponseDto
            {
                Content = content,
                FileName = fileName,
                FilePath = filePath,
                ContentType = GetMimeType(filePath),
                FileType = extension,
            };
        }

        public async Task<FileResponseDto> SaveFileAsync(IFormFile file, string subFolder)
        {
            //Get directory and file path
            var uploadsRoot = Path.Combine(_env.ContentRootPath, _settings.BaseUploadpath, subFolder);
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
                FilePath = Path.GetFullPath(filePath),
                ContentType = file.ContentType,
                FileType = extension,
            };
        }

        public void DeleteFileAsync(string filepath)
        {
            if(File.Exists(filepath))
                File.Delete(filepath);
        }

        private string GetMimeType(string path)
        {
            return MimeTypesMap.GetMimeType(path);
        }

        public bool AllowedFileType(IFormFile file)
        {
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
            var extension = Path.GetExtension(file.FileName);

            if (!allowedExtensions.Contains(extension))
            {
                return false;
            }

            return true;
        }
    }
}
