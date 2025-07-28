using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Auth;

namespace JobPortal.Application.Interfaces.Applicant
{
    public interface IApplicantService
    {
        Task<IEnumerable<ApplicantListDto>> GetAllApplicantsAsync();
        Task<ApplicantDto> GetApplicantByIdAsync(int id);
        Task<TrackApplicantDto> TrackApplicantProgressAsync(int id);
        Task LinkApplicantAsync(int id);
        Task AddApplicantAsync(CreateApplicantDto createApplicantDto);
        Task UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto);
        Task DeleteApplicantAsync(int id);
    }
}
