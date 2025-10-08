using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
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

            //Filtering Applicants
            if (!string.IsNullOrWhiteSpace(applicantEvaluationFilterDto.SearchTerm))
            {
                var search = applicantEvaluationFilterDto.SearchTerm.ToLower();
                query = query.Where(ae =>
                    ae.HiringManager.FirstName.ToLower().Contains(search) ||
                    ae.HiringManager.LastName.ToLower().Contains(search) ||
                    ae.Applicant.FirstName.ToLower().Contains(search) ||
                    ae.Applicant.MiddleName.ToLower().Contains(search) ||
                    ae.Applicant.LastName.ToLower().Contains(search) ||
                    ae.Applicant.Email.ToLower().Contains(search) ||
                    ae.Job.JobCode.ToLower().Contains(search) ||
                    ae.StatusCode.DisplayName.ToLower().Contains(search)
                );
            }

            //Sorting applicants
            bool isDesc = applicantEvaluationFilterDto.SortDirection?.ToLower() == "desc";
            query = applicantEvaluationFilterDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? query.OrderByDescending(a => a.Applicant.Id) : query.OrderBy(a => a.Applicant.Id),
                _ => isDesc ? query.OrderByDescending(a => a.Applicant.FirstName) : query.OrderBy(a => a.Applicant.FirstName),
            };

            if(applicantEvaluationFilterDto.HiringManagerId.HasValue)
            {
                query = query.Where(i => i.HiringManagerId == applicantEvaluationFilterDto.HiringManagerId);
            }

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var applicantEvaluations = await query
                .Skip((applicantEvaluationFilterDto.PageNumber - 1) * applicantEvaluationFilterDto.PageSize)
                .Take(applicantEvaluationFilterDto.PageSize)
                .ToListAsync();

            return (applicantEvaluations, totalCount);
        }

        public async Task<List<ApplicantEvaluation>> GetByAllEvaluatedApplicants()
        {
            //Get SelectedCodeId Once
            var selectedCodeId = await _dbContext.MasterCodes
               .Where(mc => mc.Id == ApplicantEvaluationCodes.Selected)
               .Select(mc => mc.Id)
               .FirstOrDefaultAsync();

            //Materialize and group data first
            var evaluatedApplicants = await _dbContext.ApplicantEvaluations
                .Include(j => j.Job)
                    .ThenInclude(jsm => jsm.JobStatusMappings)
                    .ThenInclude(m => m.MasterCode)
                .Include(a => a.Applicant)
                .GroupBy(a => a.ApplicantId)
                .Select(ae => ae.OrderByDescending(x => x.ModifiedOn).FirstOrDefault())
                .ToListAsync();

            //Apply condition in memory
            var query = evaluatedApplicants.Where(ae => ae.StatusCodeId == selectedCodeId).ToList();

            return query;
        }

        public async Task<ApplicantEvaluation> GetByIdAsync(int id)
        {
            var query = await _dbContext.ApplicantEvaluations
                .Include(u => u.HiringManager)
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(r => r.StatusCode)
                .FirstOrDefaultAsync(a => a.Id == id);
           return query;
        }

        public async Task<ApplicantEvaluation> GetByApplicantAndJobAsync(int applicantId, int jobId)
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

        public async Task<bool> IsApplicantEvaluationsExistsAsync(int applicantId, int jobId)
        {
            return await _dbContext.ApplicantEvaluations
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