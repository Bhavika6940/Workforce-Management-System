using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Domain.Entities.ApplicantEvaluations;

namespace JobPortal.Application.Interfaces.InterviewSchedules
{
    public interface IInterviewScheduleService
    {
        Task<Result<PaginatedResponse<InterviewListDto>>> GetInterviewScheduleAndRoundAsync(InterviewFilterDto interviewFilterDto);
        Task<Result<InterviewScheduleDto>> GetByApplicantAndJobAsync(RequestInterviewScheduleDto requestInterviewScheduleDto);
        Task<Result<int>> AddInterviewScheduleAsync(CreateInterviewScheduleDto createInterviewScheduleDto);
        Task<Result<int>> UpdateInterviewRoundAsync(UpdateInterviewRoundDto updateInterviewRoundDto);
        Task<Result<ApplicantEvaluation>> CheckEvaluationStatus(int applicantId, int jobId);
        Task<Result<int>> AddRoundFeedbackAndRating(AddRoundFeedbackDto addRoundFeedbackDto);
        Task<Result<int>> DeleteRoundAsync(int id);
    }
}