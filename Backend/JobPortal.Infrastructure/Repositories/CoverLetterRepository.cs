using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class CoverLetterRepository : ICoverLetterRepository
    {
        private readonly AppDBContext _dbContext;

        public CoverLetterRepository(AppDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<CoverLetter> CoverLetterGetByIdAsync(int id)
        {
            return await _dbContext.CoverLetters.FindAsync(id);
        }

        public async Task CoverLetterAddAsync(CoverLetter coverLetter)
        {
            await _dbContext.CoverLetters.AddAsync(coverLetter);
        }

        public void CoverLetterUpdateAsync(CoverLetter coverLetter)
        {
            _dbContext.CoverLetters.Update(coverLetter);
        }

        public void CoverLetterDeleteAsync(CoverLetter coverLetter)
        {
            coverLetter.IsActive = false;
            coverLetter.IsDeleted = true;
            _dbContext.CoverLetters.Update(coverLetter);
        }

        public async Task<ApplicantCoverLetterMapping> GetCoverLetterMappingAsync(int applicantId)
        {
            var result = await _dbContext.ApplicantCoverLetterMappings
                .Include(arm => arm.CoverLetter)
                .Include(arm => arm.Applicant)
                .FirstOrDefaultAsync(arm => arm.ApplicantId == applicantId);
            return result;
        }

    }
}
