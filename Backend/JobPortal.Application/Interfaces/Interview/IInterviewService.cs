using JobPortal.Application.Common;
using JobPortal.Domain.Entities.Interview;

namespace JobPortal.Application.Interfaces.Interview
{
    public interface IInterviewService
    {
        Task<Result<List<InterviewSchedule>>> GetInterviewScheduleAsync();
        Task<Result<InterviewSchedule>> InterviewScheduleGetByIdAsync();
        Task<Result<int>> AddInterviewScheduleAsync();
        Task<Result<int>> UpdateInterviewScheduleAsync();
        Task<Result<int>> DeleteInterviewScheduleAsync();
    }
}