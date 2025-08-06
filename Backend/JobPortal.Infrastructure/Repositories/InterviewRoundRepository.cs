using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class InterviewRoundRepository : IInterviewRoundRepository
    {
        private readonly AppDBContext _dbContext;
        public InterviewRoundRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<InterviewRound> GetByIdAsync(int Id)
        {
          return await _dbContext.InterviewRounds.FirstAsync(x => x.Id == Id); 
        }

        public async Task<InterviewRound> GetByApplicantIdAndRoundAsync(int applicantId, int jobId, int roundNumber)
        {
            var query = await _dbContext.InterviewRounds.Include(irs => irs.InterviewSchedule).FirstOrDefaultAsync(r => r.InterviewSchedule.ApplicantId == applicantId
            && r.InterviewSchedule.JobId == jobId && r.InterviewRoundNumber == roundNumber);
            return query;
        }

        public async Task AddAsync(InterviewRound interviewRound)
        {
            await _dbContext.InterviewRounds.AddAsync(interviewRound);
        }

        public void Update(InterviewRound interviewRound)
        {
            _dbContext.InterviewRounds.Update(interviewRound);
        }

        public void Delete(InterviewRound interviewRound)
        {
            _dbContext.InterviewRounds.Update(interviewRound);
        }
    }
}
