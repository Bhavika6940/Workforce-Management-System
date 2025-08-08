using JobPortal.Application.DTOs.File;
using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.Interfaces.Shared
{
    public interface IFileStorageService
    {
        Task<FileResponseDto> SaveFileAsync(IFormFile file, string subFolder);
        Task<FileResponseDto> GetFileAsync(string fileName, string subFolder);
        void DeleteFileAsync(string filepath);
        bool AllowedFileType(IFormFile file);
    }
}
