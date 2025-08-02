using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Domain.Entities;

namespace JobPortal.Application.Interfaces.Interview
{
    public interface IApplicantEvaluationService
    {
        Task<Result<ApplicantEvaluationDto>> GetApplicantEvaluationAsync(int applicantId);
        Task<Result<int>> AssignHiringManagerAsync(AssignHiringManagerDto assignHiringManagerDto);
        Task<Result<int>> UpdateApplicantEvaluationAsync(UpdateApplicantEvaluationDto updateApplicantEvaluation);
        Task<Result<int>> DeleteApplicantEvaluationAsync(int id);
    }
}