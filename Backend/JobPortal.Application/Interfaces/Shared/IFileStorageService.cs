using JobPortal.Application.DTOs.File;
using Microsoft.AspNetCore.Http;

namespace JobPortal.Application.Interfaces.Shared
{
    public interface IFileStorageService
    {
        Task<FileResponseDto> SaveFileAsync(IFormFile file, string subFolder);
    }
}
