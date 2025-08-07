using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class ResumeRepository : IResumeRepository
    {
        private readonly AppDBContext _dbContext;

        public ResumeRepository(AppDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<Resume> ResumeGetByIdAsync(int id)
        {
            return await _dbContext.Resumes.FindAsync(id);
        }

        public async Task ResumeAddAsync(Resume resume)
        {
            await _dbContext.Resumes.AddAsync(resume);
        }

        public void ResumeUpdateAsync(Resume resume)
        {
            _dbContext.Resumes.Update(resume);
        }

        public void ResumeDeleteAsync(Resume resume)
        {
            resume.IsActive = false;
            resume.IsDeleted = true;
            _dbContext.Resumes.Update(resume);
        }

        public async Task<ApplicantResumeMapping> GetResumeMappingAsync(int applicantId)
        {
            var result = await _dbContext.ApplicantResumeMappings
                .Include(arm => arm.Resume)
                .Include(arm => arm.Applicant)
                .FirstOrDefaultAsync(arm => arm.ApplicantId == applicantId);
            return result;
        }
    }
}
