using JobPortal.Domain.Entities.Interview;

namespace JobPortal.Application.Interfaces.Interview
{
    public interface IInterviewRepository
    {
        Task GetAll(InterviewSchedule interviewSchedule);
        Task GetByIdAsync(int id);
        Task AddAsync(InterviewSchedule interviewSchedule);
        Task UpdateAsync(InterviewSchedule interviewSchedule);
        Task DeleteAsync(InterviewSchedule interviewSchedule);
    }
}
