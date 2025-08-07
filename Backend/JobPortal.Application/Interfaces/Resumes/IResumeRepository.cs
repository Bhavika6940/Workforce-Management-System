using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Resumes
{
    public interface IResumeRepository
    {
        Task<Resume> ResumeGetByIdAsync(int id);
        Task ResumeAddAsync(Resume resume);
        void ResumeUpdateAsync(Resume resume);
        void ResumeDeleteAsync(Resume resume);
        Task<ApplicantResumeMapping> GetResumeMappingAsync(int applicantId);

    }
}
