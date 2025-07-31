using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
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
            return await _dbContext.Applicants.Include(a => a.ApplicantResumeMappings).FirstOrDefaultAsync(a => a.Id == id);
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

        public async Task ResumeAddAsync(Resume resume)
        {
            await _dbContext.Resumes.AddAsync(resume);
        }

        public void ResumeUpdateAsync(Resume resume)
        {
            _dbContext.Resumes.Update(resume);
        }

        public async Task<ApplicantResumeMapping> GetResumeFileAsync(int applicantId)
        {
            return await _dbContext.ApplicantResumeMappings
                .Include(r => r.Resume).FirstOrDefaultAsync(arm => arm.ApplicantId == applicantId);
            
            //if(applicantResumeMapping != null)
            //    await _dbContext.Resumes.FirstOrDefaultAsync(r => r.Id == applicantResumeMapping.ResumeId);
        }

        public async Task AddAsync(Applicant applicant)
        {
            await _dbContext.Applicants.AddAsync(applicant);
        }

        public void UpdateAsync(Applicant applicant)
        {
            _dbContext.Applicants.Update(applicant);
        }

        public void DeleteAsync(Applicant applicant)
        {
            var resumeMappings = _dbContext.ApplicantResumeMappings.Where(arm => arm.ApplicantId == applicant.Id);
            _dbContext.ApplicantResumeMappings.RemoveRange(resumeMappings);
            _dbContext.Applicants.Remove(applicant);
        }
    }
}
