using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Domain.Entities.Interviews;

namespace JobPortal.Application.Interfaces.InterviewRounds
{
    public interface IInterviewRoundRepository
    {
        Task<InterviewRound> GetByApplicantIdAndRoundAsync(int applicantId, int jobId, int roundNumber);
        Task AddAsync(InterviewRound interviewRound);
        void Update(InterviewRound interviewRound);
    }
}
