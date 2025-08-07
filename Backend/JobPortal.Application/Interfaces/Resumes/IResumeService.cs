using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Resumes
{
    public interface IResumeService
    {
        Task<Result<Resume>> AddResumeAsync(FileUploadDto fileUploadDto);
        Task<Result<int>> UpdateResumeAsync(FileUploadDto fileUploadDto);
        Task<Result<FileResponseDto>> GetResumeFileAsync(int applicantId);
    }
}
