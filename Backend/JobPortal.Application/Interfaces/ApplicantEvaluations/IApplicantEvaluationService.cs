using JobPortal.Application.Common;
using JobPortal.Application.DTOs.ApplicantEvaluation;

namespace JobPortal.Application.Interfaces.ApplicantEvaluations
{
    public interface IApplicantEvaluationService
    {
        Task<Result<PaginatedResponse<ApplicantEvaluationDto>>> GetAllApplicantEvaluationAsync(ApplicantEvaluationFilterDto applicantEvaluationFilterDto);
        Task<Result<ApplicantEvaluationDto>> GetApplicantEvaluationAsync(int applicantId);
        Task<Result<int>> AssignHiringManagerAsync(AssignHiringManagerDto assignHiringManagerDto);
        Task<Result<int>> UpdateApplicantEvaluationAsync(UpdateApplicantEvaluationDto updateApplicantEvaluation);
        Task<Result<int>> DeleteApplicantEvaluationAsync(int id);
    }
}