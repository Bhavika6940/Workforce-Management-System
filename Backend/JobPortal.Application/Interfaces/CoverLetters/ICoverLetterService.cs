using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.CoverLetters
{
    public interface ICoverLetterService
    {
        Task<Result<CoverLetter>> AddCoverLetterAsync(FileUploadDto fileUploadDto);
        Task<Result<int>> UpdateCoverLetterAsync(FileUploadDto fileUploadDto);
        Task<Result<FileResponseDto>> GetCoverLetterFileAsync(int applicantId);
    }
}
