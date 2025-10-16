using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Job;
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
            var query = _dbContext.Applicants
                .Include(ajm => ajm.ApplicantJobMappings)
                .Include(m => m.IdentificationCode)
                .Include(m => m.CityCode)
                .Include(m => m.StateCode)
                .Include(m => m.CountryCode)
                .AsQueryable();

            //Filtering applicants
            if (!string.IsNullOrWhiteSpace(applicantFilterDto.SearchTerm))
            {
                var search = applicantFilterDto.SearchTerm.ToLower();
                query = query.Where(a =>
                 a.FirstName.ToLower().Contains(search) ||
                 a.MiddleName.ToLower().Contains(search) ||
                 a.LastName.ToLower().Contains(search) ||
                 a.Email.ToLower().Contains(search) ||
                 a.TechnologyStack.ToLower().Contains(search)
                );
            }

            //Sorting applicants
            bool isDesc = applicantFilterDto.SortDirection?.ToLower() == "desc";
            query = applicantFilterDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? query.OrderByDescending(a => a.Id) : query.OrderBy(a => a.Id),
                _ => isDesc ? query.OrderByDescending(a => a.FirstName) : query.OrderBy(a => a.FirstName),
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

        public async Task<List<Applicant>> GetAllApplicantsAsync()
        {
            var query = await _dbContext.Applicants
             .Where(a => a.IsActive)
             .ToListAsync();
            return query;
        }

        public async Task<List<ApplicantJobMapping>> GetByAllLinkedJobApplicants()
        {
            var query = await _dbContext.ApplicantJobMappings
                .Include(j => j.Job)
                    .ThenInclude(jsm => jsm.JobStatusMappings)
                    .ThenInclude(jsm => jsm.MasterCode)
                .Include(a => a.Applicant)
                .GroupBy(a => a.ApplicantId)
                .Select(ajm => ajm.OrderByDescending(x => x.ModifiedOn).FirstOrDefault())
                .ToListAsync();
            return query;
        }

        public async Task<Applicant> GetByIdAsync(int id)
        {
            var query = await _dbContext.Applicants
                .Include(m => m.IdentificationCode)
                .Include(m => m.CityCode)
                .Include(m => m.StateCode)
                .Include(m => m.CountryCode)
                .Include(ajm => ajm.ApplicantJobMappings)
                .Include(arm => arm.ApplicantResumeMappings)
                    .ThenInclude(r => r.Resume)
                .Include(acm => acm.ApplicantCoverLetterMappings)
                    .ThenInclude(r => r.CoverLetter)
                .FirstOrDefaultAsync(a => a.Id == id);

            return query;
        }

        public async Task<ApplicantJobMapping> GetApplicantJobMappingByApplicantIdAsync(int applicantId)
        {
            var query = await _dbContext.ApplicantJobMappings
                .Where(ajm => ajm.ApplicantId == applicantId)
                .OrderByDescending(ajm => ajm.ModifiedOn)
                .FirstOrDefaultAsync();
            return query;
        }

        public async Task<bool> isExistingEmailId(string emailId)
        {
            return await _dbContext.Applicants.AnyAsync(applicant => applicant.Email == emailId);
        }

        public async Task<bool> isExistingPhone(string phoneNumber)
        {
            return await _dbContext.Applicants.AnyAsync(applicant => applicant.Phone == phoneNumber);
        }

        public async Task<bool> IsApplicantLinkedToJobAsync(int applicantId, int jobId)
        {
            return await _dbContext.ApplicantJobMappings
                .AnyAsync(ajm => ajm.ApplicantId == applicantId && ajm.JobId == jobId);
        }

        public async Task<bool> IsJobLinkedToApplicant(int jobId)
        {
            return await _dbContext.ApplicantJobMappings
                .AnyAsync(ajm => ajm.JobId == jobId);
        }

        public async Task LinkApplicantAsync(ApplicantJobMapping applicantJobMapping)
        {
            await _dbContext.ApplicantJobMappings.AddAsync(applicantJobMapping);
        }

        public void ChangeApplicantStatusAsync(ApplicantJobMapping applicantJobMapping)
        {
            _dbContext.ApplicantJobMappings.Update(applicantJobMapping);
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

    }
}