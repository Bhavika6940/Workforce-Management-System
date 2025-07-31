using JobPortal.Application.DTOs.Applicant;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantRepository
    {
        Task<(List<Applicant>, int count)> GetAllWithFilterAsync(ApplicantFilterDto applicantFilterDto);
        Task<Applicant> GetByIdAsync(int id);
        Task LinkApplicantAsync(ApplicantJobMapping applicantJobMapping);
        Task<ApplicantJobMapping> TrackApplicantStatusAsync(int id);
        Task ResumeAddAsync(Resume resume);
        void ResumeUpdateAsync(Resume resume);
        Task<ApplicantResumeMapping> GetResumeFileAsync(int applicantId);
        Task AddAsync(Applicant applicant);
        void UpdateAsync(Applicant applicant);
        void DeleteAsync(Applicant applicant);
    }
}
