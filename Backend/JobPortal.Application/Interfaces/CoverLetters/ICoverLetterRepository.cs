using JobPortal.Domain.Entities.Applicants;

namespace JobPortal.Application.Interfaces.CoverLetters
{
    public interface ICoverLetterRepository
    {
        Task<CoverLetter> CoverLetterGetByIdAsync(int id);
        Task CoverLetterAddAsync(CoverLetter coverLetter);
        void CoverLetterUpdateAsync(CoverLetter coverLetter);
        void CoverLetterDeleteAsync(CoverLetter coverLetter);
        Task<ApplicantCoverLetterMapping> GetCoverLetterMappingAsync(int applicantId);
    }
}
