using JobPortal.Application.DTOs.Education;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.Educations
{
    public interface IEducationRepository
    {
        Task<bool> GetByEducationTypeAsync(int applicantId, int educationCodeId);
        Task<List<Education>> GetByApplicantIdAsync(int applicantId);
        Task<Education> GetByIdAsync(int id);
        Task AddAsync(Education education);
        void Update(Education education);
        void Delete(Education education);
    }
}