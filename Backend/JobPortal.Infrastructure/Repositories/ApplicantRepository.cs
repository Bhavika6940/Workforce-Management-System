using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class ApplicantRepository : IApplicantRepository
    {
        private readonly AppDBContext _dbContext;

        public ApplicantRepository(AppDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        #region Applicant db operations

        public async Task<(List<Applicant>, int count)> GetAllWithFilterAsync(ApplicantFilterDto applicantFilterDto)
        {
            var query = _dbContext.Applicants.Where(a => a.IsActive == true).AsQueryable();

            //Filtering applicants
            if (!string.IsNullOrWhiteSpace(applicantFilterDto.SearchTerm))
            {
                var search = applicantFilterDto.SearchTerm.ToLower();
                query = query.Where(a =>
                 a.FirstName.ToLower().Contains(search) ||
                 a.MiddleName.ToLower().Contains(search) ||
                 a.LastName.ToLower().Contains(search) ||
                 a.Email.ToLower().Contains(search)
                );
            }

            //Sorting applicants
            bool isDesc = applicantFilterDto.SortDirection?.ToLower() == "desc";
            query = applicantFilterDto.SortBy?.ToLower() switch
            {
                "firstname" => isDesc ? query.OrderByDescending(a => a.FirstName) : query.OrderBy(a => a.FirstName),
                _ => isDesc ? query.OrderByDescending(a => a.LastName) : query.OrderBy(a => a.LastName),
            };

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var applicants = await query
                .Skip((applicantFilterDto.PageNumber - 1) * applicantFilterDto.PageSize)
                .Take(applicantFilterDto.PageSize)
                .ToListAsync();

            return (applicants, totalCount);
        }

        public async Task<Applicant> GetByIdAsync(int id)
        {
            return await _dbContext.Applicants
                .Include(a => a.ApplicantResumeMappings)
                .Include(a => a.ApplicantCoverLetterMappings)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int jobId)
        {
            return await _dbContext.ApplicantJobMappings
                .AnyAsync(ajm => ajm.ApplicantId == applicantId && ajm.JobId == jobId);
        }

        public async Task LinkApplicantAsync(ApplicantJobMapping applicantJobMapping)
        {
            await _dbContext.ApplicantJobMappings.AddAsync(applicantJobMapping);
        }

        public async Task<ApplicantJobMapping> TrackApplicantStatusAsync(int id)
        {
            var appJobMapping = await _dbContext.ApplicantJobMappings
                .Include(aj => aj.Applicant)
                .Include(aj => aj.Job)
                .Include(aj => aj.MasterCode)
                .Where(aj => aj.ApplicantId == id)
                .OrderByDescending(aj => aj.ModifiedOn)
                .FirstOrDefaultAsync();

            return appJobMapping;
        }

        public async Task AddAsync(Applicant applicant)
        {
            await _dbContext.Applicants.AddAsync(applicant);
        }

        public void Update(Applicant applicant)
        {
            _dbContext.Applicants.Update(applicant);
        }

        public void Delete(Applicant applicant)
        {
            _dbContext.Applicants.Update(applicant);
        }

        public async Task DeleteApplicantResumeMappingAsync(int applicantId)
        {
            var appResumeMappings = await _dbContext.ApplicantResumeMappings.Where(arm => arm.ApplicantId == applicantId).ToListAsync();
            _dbContext.ApplicantResumeMappings.RemoveRange(appResumeMappings);

            foreach (var mapping in appResumeMappings)
            {
                mapping.IsDeleted = true;
                _dbContext.Resumes.Update(mapping.Resume);
            }
        }

        public async Task DeleteApplicantCoverLetterMappingAsync(int applicantId)
        {
            var appCoverLetterMappings = await _dbContext.ApplicantCoverLetterMappings.Where(arm => arm.ApplicantId == applicantId).ToListAsync();
            if(appCoverLetterMappings != null && appCoverLetterMappings.Count > 0)
            {
                _dbContext.ApplicantCoverLetterMappings.RemoveRange(appCoverLetterMappings);
                foreach (var mapping in appCoverLetterMappings)
                {
                    mapping.IsDeleted = true;
                    _dbContext.CoverLetters.Update(mapping.CoverLetter);
                }
            }
        }

        #endregion

        #region Resume database operations

        public async Task<Resume> ResumeGetByIdAsync(int id)
        {
            return await _dbContext.Resumes.FindAsync(id);
        }

        public async Task ResumeAddAsync(Resume resume)
        {
            await _dbContext.Resumes.AddAsync(resume);
        }

        public void ResumeUpdateAsync(Resume resume)
        {
            _dbContext.Resumes.Update(resume);
        }

        public void ResumeDeleteAsync(Resume resume)
        {
            resume.IsActive = false;
            resume.IsDeleted = true;
            _dbContext.Resumes.Update(resume);
        }

        public async Task<ApplicantResumeMapping> GetResumeMappingAsync(int applicantId)
        {
            var result = await _dbContext.ApplicantResumeMappings
                .Include(arm => arm.Resume)
                .Include(arm => arm.Applicant)
                .FirstOrDefaultAsync(arm => arm.ApplicantId == applicantId);
            return result;
        }

        #endregion

        #region CoverLetter database operations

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

        #endregion
    }
}