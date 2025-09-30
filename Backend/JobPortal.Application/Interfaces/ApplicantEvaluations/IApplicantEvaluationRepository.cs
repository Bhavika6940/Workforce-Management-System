using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.ApplicantEvaluations
{
    public interface IApplicantEvaluationRepository
    {
        Task<(List<ApplicantEvaluation>, int totalCount)> GetAllWithFilterAsync(ApplicantEvaluationFilterDto applicantEvaluationFilterDto);
        Task<List<ApplicantEvaluation>> GetByAllEvaluatedApplicants();
        Task<ApplicantEvaluation> GetByIdAsync(int id);
        Task<ApplicantEvaluation> GetByApplicantAndJobAsync(int applicantId, int jobId);
        Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int jobId);
        Task<bool> IsApplicantEvaluationsExistsAsync(int applicantId, int jobId);
        Task AddAsync(ApplicantEvaluation applicantEvaluation);
        void UpdateAsync(ApplicantEvaluation applicantEvaluation);
        void DeleteAsync(ApplicantEvaluation applicantEvaluation);
    }
}
