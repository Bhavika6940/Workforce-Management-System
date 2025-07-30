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
        Task ResumeUploadAsync(Resume resume);
        Task AddAsync(Applicant applicant);
        void UpdateAsync(Applicant applicant);
        void DeleteAsync(Applicant applicant);
    }
}
