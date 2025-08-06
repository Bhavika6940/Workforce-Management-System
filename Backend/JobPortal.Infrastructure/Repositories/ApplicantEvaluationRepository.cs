using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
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

        public async Task<(List<ApplicantEvaluation>, int totalCount)> GetAllWithFilterAsync(ApplicantEvaluationFilterDto applicantEvaluationFilterDto)
        {
            var query = _dbContext.ApplicantEvaluations
                .Include(u => u.HiringManager)
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(r => r.StatusCode)
                .AsQueryable();

            //Filtering applicants
            if (!string.IsNullOrWhiteSpace(applicantEvaluationFilterDto.SearchTerm))
            {
                var search = applicantEvaluationFilterDto.SearchTerm.ToLower();
                query = query.Where(a =>
                    a.Applicant.FirstName.ToLower().Contains(search) ||
                    a.Applicant.MiddleName.ToLower().Contains(search) ||
                    a.Applicant.LastName.ToLower().Contains(search) ||
                    a.Applicant.Email.ToLower().Contains(search) ||
                    a.Job.JobCode.ToLower().Contains(search) ||
                    a.StatusCode.DisplayName.ToLower().Contains(search)
                );
            }

            //Sorting applicants
            bool isDesc = applicantEvaluationFilterDto.SortDirection?.ToLower() == "desc";
            query = applicantEvaluationFilterDto.SortBy?.ToLower() switch
            {
                "firstname" => isDesc ? query.OrderByDescending(a => a.Applicant.FirstName) : query.OrderBy(a => a.Applicant.FirstName),
                _ => isDesc ? query.OrderByDescending(a => a.Applicant.LastName) : query.OrderBy(a => a.Applicant.LastName),
            };

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var applicantEvaluations = await query
                .Skip((applicantEvaluationFilterDto.PageNumber - 1) * applicantEvaluationFilterDto.PageSize)
                .Take(applicantEvaluationFilterDto.PageSize)
                .ToListAsync();

            return (applicantEvaluations, totalCount);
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

        public async Task<ApplicantEvaluation> GetByApplicantandJobAsync(int applicantId, int jobId)
        {
            var query = await _dbContext.ApplicantEvaluations
                .Include(r => r.StatusCode)
                .FirstOrDefaultAsync(a => a.ApplicantId == applicantId && a.JobId == jobId);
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
            _dbContext.ApplicantEvaluations.Update(applicantEvaluation);
        }

    }
}