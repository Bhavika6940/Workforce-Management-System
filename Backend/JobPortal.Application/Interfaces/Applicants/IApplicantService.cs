using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantService
    {
        Task<Result<PaginatedResponse<ApplicantListDto>>> GetAllApplicantsAsync(ApplicantFilterDto applicantFilterDto);
        Task<Result<ApplicantDto>> GetApplicantByIdAsync(int id);
        Task<Result<TrackApplicantDto>> TrackApplicantProgressAsync(int id);
        Task<Result<int>> LinkApplicantAsync(LinkApplicantDto linkApplicantDto);
        Task<Result<int>> AddApplicantAsync(CreateApplicantDto createApplicantDto);
        Task<Result<int>> UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto);
        Task<Result<int>> DeleteApplicantAsync(int id);

        Task<Result<Resume>> AddResumeAsync(FileUploadDto fileUploadDto);
        Task<Result<int>> UpdateResumeAsync(FileUploadDto fileUploadDto);
        Task<Result<FileResponseDto>> GetResumeFileAsync(int applicantId);
 
        Task<Result<CoverLetter>> AddCoverLetterAsync(FileUploadDto fileUploadDto);
        Task<Result<int>> UpdateCoverLetterAsync(FileUploadDto fileUploadDto);
        Task<Result<FileResponseDto>> GetCoverLetterFileAsync(int applicantId);
    }
}
