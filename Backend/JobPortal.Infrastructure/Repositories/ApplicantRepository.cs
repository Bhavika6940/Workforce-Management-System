using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Domain.Entities.Applicant;
using JobPortal.Infrastructure.Data;

namespace JobPortal.Infrastructure.Repositories
{
    public class ApplicantRepository : IApplicantRepository
    {
        private readonly AppDBContext _dbContext; 
        
        public ApplicantRepository(AppDBContext dBContext) 
        {
            _dbContext = dBContext;
        }

        public async Task ResumeUploadAsync(Resume resume)
        {
            await _dbContext.Resumes.AddAsync(resume);
        }

        public async Task AddAsync(Applicant applicant)
        {
            await _dbContext.Applicants.AddAsync(applicant);
        }

        public void UpdateAsync(Applicant applicant)
        {
            _dbContext.Applicants.Update(applicant);
        }

        public void DeleteAsync(Applicant applicant)
        {
            _dbContext.Applicants.Remove(applicant);
        }

    }
}
