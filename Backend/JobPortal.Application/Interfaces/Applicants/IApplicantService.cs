using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Resume;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantService
    {
        Task<IEnumerable<ApplicantListDto>> GetAllApplicantsAsync();
        Task<ApplicantDto> GetApplicantByIdAsync(int id);
        Task<TrackApplicantDto> TrackApplicantProgressAsync(int id);
        Task LinkApplicantAsync(int id);
        Task<Result<int>> UploadResumeAsync(ResumeUploadDto resumeUploadDto);
        Task<Result<int>> AddApplicantAsync(CreateApplicantDto createApplicantDto);
        Task<Result<int>> UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto);
        Task<Result<int>> DeleteApplicantAsync(int id);
    }
}
