using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.Interfaces.Interview;
using JobPortal.Domain.Entities.Interview;

namespace JobPortal.Application.Services
{
    public class InterviewService : IInterviewService
    {
        public Task<Result<int>> AddInterviewScheduleAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Result<int>> DeleteInterviewScheduleAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Result<List<InterviewSchedule>>> GetInterviewScheduleAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Result<InterviewSchedule>> InterviewScheduleGetByIdAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Result<int>> UpdateInterviewScheduleAsync()
        {
            throw new NotImplementedException();
        }
    }
}
