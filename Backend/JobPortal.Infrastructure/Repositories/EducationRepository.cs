using JobPortal.Application.Interfaces.Educations;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class EducationRepository : IEducationRepository
    {
        private readonly AppDBContext _dbContext;

        public EducationRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> GetByEducationTypeAsync(int applicantId, int educationCodeId)
        {
            return await _dbContext.ApplicantEducationMappings
                    .AnyAsync(e => e.ApplicantId == applicantId && e.EducationCodeId == educationCodeId);
        }

        public async Task<List<Education>> GetByApplicantIdAsync(int applicantId)
        {
            return await _dbContext.Educations
                .Include(e => e.ApplicantEducationMappings)
                        .ThenInclude(e => e.EducationCode)
                .Where(e => e.ApplicantId == applicantId)
                .ToListAsync(); 
        }

        public async Task<Education> GetByIdAsync(int id)
        {
            var query =  await _dbContext.Educations
                .Include(e => e.ApplicantEducationMappings)
                        .ThenInclude(e => e.EducationCode)
                .FirstOrDefaultAsync(e => e.Id == id);
            return query;
        }

        public async Task AddAsync(Education education)
        {
            await _dbContext.Educations.AddAsync(education);
        }

        public void Update(Education education)
        {
            _dbContext.Educations.Update(education);
        }

        public void Delete(Education education)
        {
            _dbContext.Educations.Update(education);
        }
      
    }
}
