using JobPortal.Application.DTOs.Applicant;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantRepository
    {
        Task<(List<Applicant>, int count)> GetAllWithFilterAsync(ApplicantFilterDto applicantFilterDto);
        Task<Applicant> GetByIdAsync(int id);
        Task<ApplicantJobMapping> TrackApplicantStatusAsync(int id);
        Task LinkApplicantAsync(ApplicantJobMapping applicantJobMapping);
        Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int resumeId);

        Task AddAsync(Applicant applicant);
        void Update(Applicant applicant);
        void Delete(Applicant applicant);
        Task DeleteApplicantResumeMappingAsync(int applicantId);
        Task DeleteApplicantCoverLetterMappingAsync(int applicantId);

        Task<Resume> ResumeGetByIdAsync(int id);
        Task ResumeAddAsync(Resume resume);
        void ResumeUpdateAsync(Resume resume);
        void ResumeDeleteAsync(Resume resume);
        Task<ApplicantResumeMapping> GetResumeMappingAsync(int applicantId);

        Task<CoverLetter> CoverLetterGetByIdAsync(int id);
        Task CoverLetterAddAsync(CoverLetter coverLetter);
        void CoverLetterUpdateAsync(CoverLetter coverLetter);
        void CoverLetterDeleteAsync(CoverLetter coverLetter);
        Task<ApplicantCoverLetterMapping> GetCoverLetterMappingAsync(int applicantId);
    }
}
