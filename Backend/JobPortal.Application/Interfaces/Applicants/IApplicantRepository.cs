using JobPortal.Domain.Entities.Applicant;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantRepository
    {
        Task ResumeUploadAsync(Resume resume);
        Task AddAsync(Applicant applicant);
        void UpdateAsync(Applicant applicant);
        void DeleteAsync(Applicant applicant);
    }
}
