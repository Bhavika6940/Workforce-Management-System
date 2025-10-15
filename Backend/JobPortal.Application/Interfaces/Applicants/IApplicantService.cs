using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantService
    {
        Task<Result<PaginatedResponse<ApplicantListDto>>> GetAllApplicantsAsync(ApplicantFilterDto applicantFilterDto);
        Task<Result<List<GetAllApplicantDto>>> GetAllApplicantsAsync();
        Task<Result<ApplicantDto>> GetApplicantByIdAsync(int id);
        Task<Result<List<JobApplicantLinkDto>>> GetAllLinkedJobApplicantAsync();
        Task<Result<TrackApplicantDto>> TrackApplicantProgressAsync(int id);
        Task<Result<int>> LinkApplicantAsync(LinkApplicantDto linkApplicantDto);
        Task<Result<int>> ChangeApplicantStatusAsync(ChangeApplicantStatusDto changeApplicantStatusDto);
        Task<Result<int>> AddApplicantAsync(CreateApplicantDto createApplicantDto);
        Task<Result<int>> UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto);
        Task<Result<int>> DeleteApplicantAsync(int id);
    }
}