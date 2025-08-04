using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.Interviews;

namespace JobPortal.Application.Interfaces.InterviewRounds
{
    public interface IInterviewRoundRepository
    {
        Task AddAsync(InterviewRound interviewRound);
    }
}
