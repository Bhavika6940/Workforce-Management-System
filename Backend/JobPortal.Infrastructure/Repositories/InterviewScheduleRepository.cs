using DocumentFormat.OpenXml.Bibliography;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class InterviewScheduleRepository : IInterviewScheduleRepository
    {
        private readonly AppDBContext _dbContext;

        public InterviewScheduleRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(List<InterviewSchedule>, int count)> GetAllWithFilterAsync(InterviewFilterDto interviewFilterDto)
        {
            var query = _dbContext.InterviewSchedules
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(ir => ir.InterviewRounds)
                    .ThenInclude(u => u.Interviewer)
                .Include(ir => ir.InterviewRounds)
                    .ThenInclude(m => m.StatusCode)
                .Where(i => i.IsActive == true)
                .AsQueryable();

            //Filtering applicants
            if (!string.IsNullOrWhiteSpace(interviewFilterDto.SearchTerm))
            {
                var search = interviewFilterDto.SearchTerm.ToLower();
                query = query.Where(irs =>
                 irs.Applicant.FirstName.Contains(search) ||
                 irs.Applicant.LastName.Contains(search) ||
                 irs.Applicant.Email.ToLower().Contains(search) ||
                 irs.Job.JobCode.ToLower().Contains(search) ||
                 irs.Job.Title.ToLower().Contains(search)
                );
            }

            //Sorting applicants
            bool isDesc = interviewFilterDto.SortDirection?.ToLower() == "desc";
            query = interviewFilterDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? query.OrderByDescending(a => a.Applicant.Id) : query.OrderBy(a => a.Applicant.Id),
                _ => isDesc ? query.OrderByDescending(a => a.Applicant.FirstName) : query.OrderBy(a => a.Applicant.FirstName),
            };

            if(interviewFilterDto.InterviewerId.HasValue)
            {
                query = query.Where(i => i.InterviewRounds.Any(r => r.InterviewerId == interviewFilterDto.InterviewerId.Value));
            }

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var interviews = await query
                .Skip((interviewFilterDto.PageNumber - 1) * interviewFilterDto.PageSize)
                .Take(interviewFilterDto.PageSize)
                .Select(i => new InterviewSchedule
                {
                    Id = i.Id,
                    Applicant = i.Applicant,
                    Job = i.Job,
                    IsActive = i.IsActive,
                    CreatedOn = i.CreatedOn,
                    CreatedBy = i.CreatedBy,
                    InterviewRounds = i.InterviewRounds
                        .Where(r => !interviewFilterDto.InterviewerId.HasValue 
                        || r.InterviewerId == interviewFilterDto.InterviewerId.Value).ToList()
                })
                .ToListAsync();

            return (interviews, totalCount);
        }

        public async Task<InterviewSchedule> GetScheduleWithRoundAsync(RequestInterviewScheduleDto requestInterviewScheduleDto)
        {
            var query = await _dbContext.InterviewSchedules
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(irs => irs.InterviewRounds
                    .Where(r => r.InterviewRoundNumber == requestInterviewScheduleDto.InterviewRoundNumber))
                .ThenInclude(u => u.Interviewer)
                .Include(irs => irs.InterviewRounds)
                    .ThenInclude(m => m.StatusCode)
                .FirstOrDefaultAsync(a => a.Id == requestInterviewScheduleDto.Id);
  
            return query;
        }

        public async Task<InterviewSchedule> GetScheduleAsync(int applicantId, int JobId)
        {
            return await _dbContext.InterviewSchedules.Include(irs => irs.InterviewRounds).FirstOrDefaultAsync(a => a.ApplicantId == applicantId && a.JobId == JobId); 
        }

        public async Task<InterviewSchedule> GetByIdAsync(int Id)
        {
            var query =  await _dbContext.InterviewSchedules
                .Include(irs => irs.InterviewRounds)
                .FirstOrDefaultAsync(x => x.Id == Id);
            return query;
        }

        public async Task<bool> IsAppEvaluationLinkedToIntSchedules(int applicantEvaluationId)
        {
            return await _dbContext.InterviewSchedules
                .AnyAsync(ajm => ajm.ApplicantEvaluationId == applicantEvaluationId);
        }

        public async Task AddAsync(InterviewSchedule interviewSchedule)
        {
            await _dbContext.InterviewSchedules.AddAsync(interviewSchedule);
        }

        public void Delete(InterviewSchedule interviewSchedule)
        {
            _dbContext.InterviewSchedules.Update(interviewSchedule);
        }
    }
}
