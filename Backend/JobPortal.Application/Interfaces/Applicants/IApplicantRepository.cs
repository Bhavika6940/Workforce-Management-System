using JobPortal.Application.DTOs.Applicant;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Applicants
{
    public interface IApplicantRepository
    {
        Task<(List<Applicant>, int count)> GetAllWithFilterAsync(ApplicantFilterDto applicantFilterDto);
        Task<List<Applicant>> GetAllApplicantsAsync();
        Task<Applicant> GetByIdAsync(int id);
        Task<ApplicantJobMapping> GetApplicantJobMappingByApplicantIdAsync(int applicantId);
        Task<List<ApplicantJobMapping>> GetByAllLinkedJobApplicants();
        Task<bool> isExistingEmailId(string emailId);
        Task<bool> isExistingPhone(string phoneNumber);
        Task<ApplicantJobMapping> TrackApplicantStatusAsync(int id);
        Task LinkApplicantAsync(ApplicantJobMapping applicantJobMapping);
        void ChangeApplicantStatusAsync(ApplicantJobMapping applicantJobMapping);
        Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int resumeId);
        Task<bool> IsJobLinkedToApplicant(int jobId);
        Task AddAsync(Applicant applicant);
        void Update(Applicant applicant);
        void Delete(Applicant applicant);
    }
}
