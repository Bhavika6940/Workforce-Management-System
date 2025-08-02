using JobPortal.Domain.Entities.ApplicantEvaluations;

namespace JobPortal.Application.Interfaces.Interview
{
    public interface IApplicantEvaluationRepository
    {
        Task GetAllAsync(ApplicantEvaluation applicantEvaluation);
        Task<ApplicantEvaluation> GetByIdAsync(int id);
        Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int jobId);
        Task AddAsync(ApplicantEvaluation applicantEvaluation);
        void UpdateAsync(ApplicantEvaluation applicantEvaluation);
        void DeleteAsync(ApplicantEvaluation applicantEvaluation);
    }
}
