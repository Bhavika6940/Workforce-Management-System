using DocumentFormat.OpenXml.Bibliography;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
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

        public async Task<(List<InterviewFlatDto>, int count)> GetAllWithFilterAsync(InterviewFilterDto interviewFilterDto)
        {
            var schedules = _dbContext.InterviewSchedules
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(ir => ir.InterviewRounds)
                    .ThenInclude(u => u.Interviewer)
                .Include(ir => ir.InterviewRounds)
                    .ThenInclude(m => m.StatusCode)
                .AsNoTracking()
                .Where(i => i.IsActive == true);

            //Filtering applicants
            if (!string.IsNullOrWhiteSpace(interviewFilterDto.SearchTerm))
            {
                var search = interviewFilterDto.SearchTerm.ToLower();
                schedules = schedules.Where(irs =>
                 irs.Applicant.FirstName.Contains(search) ||
                 irs.Applicant.LastName.Contains(search) ||
                 irs.Applicant.Email.ToLower().Contains(search) ||
                 irs.Job.JobCode.ToLower().Contains(search) ||
                 irs.Job.Title.ToLower().Contains(search) ||
                 irs.InterviewRounds.Any(i => i.Interviewer.FirstName.Contains(search) || i.Interviewer.LastName.Contains(search))
                );
            }

            var flatQuery = schedules
                .SelectMany(i => i.InterviewRounds.Where(r => r.IsActive)
                .Select(r => new InterviewFlatDto
                {
                    Id = i.Id,
                    ApplicantId = i.ApplicantId,
                    ApplicantName = (i.Applicant.FirstName) + " " + (i.Applicant.MiddleName) + " " + (i.Applicant.LastName),
                    JobCode = i.Job.JobCode,
                    InterviewRoundId = r.Id,
                    InterviewRoundNumber = r.InterviewRoundNumber,
                    InterviewerId = r.InterviewerId,
                    InterviewerName = (r.Interviewer.FirstName) + " " + (r.Interviewer.LastName),
                    InterviewStartDateFormatted = r.InterviewStart.Value.ToString("dd-MMM-yyyy HH:mm"),
                    InterviewEndDateFormatted = r.InterviewEnd.Value.ToString("dd-MMM-yyyy HH:mm"),
                    InterviewDetails = r.InterviewDetails,
                    Feedback = r.Feedback,
                    Rating = r.Rating,
                    StatusCodeId = r.StatusCodeId,
                    Status = r.StatusCode.DisplayName,
                }));

            //Sorting applicants
            bool isDesc = interviewFilterDto.SortDirection?.ToLower() == "desc";
            flatQuery = interviewFilterDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? flatQuery.OrderByDescending(a => a.Id) : flatQuery.OrderBy(a => a.Id),
                _ => isDesc ? flatQuery.OrderByDescending(a => a.ApplicantName) : flatQuery.OrderBy(a => a.ApplicantName),
            };

            if (interviewFilterDto.InterviewerId.HasValue)
            {
                flatQuery = flatQuery.Where(r => r.InterviewerId == interviewFilterDto.InterviewerId.Value);
            }

            //Total count before pagination
            int totalCount = await flatQuery.CountAsync();

            //Pagination
            var interviews = await flatQuery
                .Skip((interviewFilterDto.PageNumber - 1) * interviewFilterDto.PageSize)
                .Take(interviewFilterDto.PageSize)
                //.Select(i => new InterviewSchedule
                //{
                //    Id = i.Id,
                //    Applicant = i.Applicant,
                //    Job = i.Job,
                //    IsActive = i.IsActive,
                //    CreatedOn = i.CreatedOn,
                //    CreatedBy = i.CreatedBy,
                //    InterviewRounds = i.InterviewRounds
                //        .Where(r => !interviewFilterDto.InterviewerId.HasValue 
                //        || r.InterviewerId == interviewFilterDto.InterviewerId.Value).ToList()
                //})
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
