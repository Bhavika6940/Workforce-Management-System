using JobPortal.Application.Interfaces.Interview;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class ApplicantEvaluationRepository : IApplicantEvaluationRepository
    {
        private readonly AppDBContext _dbContext;

        public ApplicantEvaluationRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task GetAllAsync(ApplicantEvaluation applicantEvaluation)
        {
            throw new NotImplementedException();
        }
        public async Task<ApplicantEvaluation> GetByIdAsync(int applicantId)
        {
            var query = await _dbContext.ApplicantEvaluations
                .Include(u => u.HiringManager)
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(r => r.StatusCode)
                .FirstOrDefaultAsync(a => a.ApplicantId == applicantId);
           return query;
        }
        public async Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int jobId)
        {
            return await _dbContext.ApplicantJobMappings
                .AnyAsync(ajm => ajm.ApplicantId == applicantId && ajm.JobId == jobId);
        }

        public async Task AddAsync(ApplicantEvaluation applicantEvaluation)
        { 
            await _dbContext.ApplicantEvaluations.AddAsync(applicantEvaluation);
        }

        public void UpdateAsync(ApplicantEvaluation applicantEvaluation)
        {
            _dbContext.ApplicantEvaluations.Update(applicantEvaluation);
        }
        public void DeleteAsync(ApplicantEvaluation applicantEvaluation)
        {
            _dbContext.ApplicantEvaluations.Remove(applicantEvaluation);
        }

    }
}
