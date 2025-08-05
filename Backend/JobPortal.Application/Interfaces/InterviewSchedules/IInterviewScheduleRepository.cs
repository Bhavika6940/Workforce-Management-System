using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Domain.Entities.Interview;

namespace JobPortal.Application.Interfaces.InterviewSchedules
{
    public interface IInterviewScheduleRepository
    {
        Task<(List<InterviewSchedule>, int count)> GetAllWithFilterAsync(InterviewFilterDto interviewFilterDto);
        Task<InterviewSchedule> GetScheduleWithRoundAsync(RequestInterviewScheduleDto requestInterviewScheduleDto);
        Task<InterviewSchedule> GetScheduleAsync(int applicantId, int JobId);
        Task AddAsync(InterviewSchedule interviewSchedule);
    }
}
