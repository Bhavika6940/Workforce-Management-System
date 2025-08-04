using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Infrastructure.Data;

namespace JobPortal.Infrastructure.Repositories
{
    public class InterviewRoundRepository : IInterviewRoundRepository
    {
        private readonly AppDBContext _dbContext;
        public InterviewRoundRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(InterviewRound interviewRound)
        {
            await _dbContext.InterviewRounds.AddAsync(interviewRound);
        }
    }
}
