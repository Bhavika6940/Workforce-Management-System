using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Domain.Entities.Interview;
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

        public async Task<InterviewSchedule> GetScheduleWithRoundAsync(RequestInterviewScheduleDto requestInterviewScheduleDto)
        {
            var query = await _dbContext.InterviewSchedules
                .Include(a => a.Applicant)
                .Include(j => j.Job)
                .Include(irs => irs.InterviewRounds)
                .ThenInclude(u => u.Interviewer)
                .FirstOrDefaultAsync(a => a.ApplicantId == requestInterviewScheduleDto.ApplicantId 
                && a.JobId == requestInterviewScheduleDto.JobId);

            return query;
        }

        public async Task<InterviewSchedule> GetScheduleAsync(int applicantId, int JobId)
        {
            return await _dbContext.InterviewSchedules.Include(irs => irs.InterviewRounds).FirstOrDefaultAsync(a => a.ApplicantId == applicantId && a.JobId == JobId); 
        }

        public async Task AddAsync(InterviewSchedule interviewSchedule)
        {
            await _dbContext.InterviewSchedules.AddAsync(interviewSchedule);
        }
    }
}
