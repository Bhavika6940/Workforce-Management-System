using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Resume;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Applicant;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace JobPortal.Application.Services
{
    public class ApplicantService : IApplicantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApplicantService> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public ApplicantService(IHttpContextAccessor httpContextAccessor,ILogger<ApplicantService> logger,IMapper mapper, IUnitOfWork uow) 
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _mapper = mapper;
            _uow = uow;
        }

        public Task<IEnumerable<ApplicantListDto>> GetAllApplicantsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ApplicantDto> GetApplicantByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task LinkApplicantAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TrackApplicantDto> TrackApplicantProgressAsync(int id)
        {
            throw new NotImplementedException();
        }

        private int GetCurrentUserId()
        {
            //Find logged in user id 
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdString, out var id) ? id : throw new UnauthorizedAccessException();
        }

        public async Task<Result<int>> AddApplicantAsync(CreateApplicantDto createApplicantDto)
        {

            //Get current user id and date for job creation
            var currentUserId = GetCurrentUserId();

            //Add applicant details map with resume
            var applicant = _mapper.Map<Applicant>(createApplicantDto);
            applicant.CreatedBy = currentUserId;
            applicant.ModifiedBy = currentUserId;
            applicant.ApplicantResumeMappings = new List<ApplicantResumeMapping>
            {
                new ApplicantResumeMapping
                {
                    ResumeId = createApplicantDto.ResumeId,
                    CreatedBy = GetCurrentUserId(),
                    ModifiedBy = GetCurrentUserId(),
                }
            };

            await _uow.Applicants.AddAsync(applicant);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(applicant.Id, "Applicant created successfully");
        }

        
        public async Task<Result<int>> UploadResumeAsync(ResumeUploadDto resumeUploadDto)
        {
            if(resumeUploadDto.File == null || resumeUploadDto.File.Length == 0) 
            {
                _logger.LogWarning(" Resume file uploaded cannot be emty or null.");
                return Result<int>.Fail("Resume file is empty or null.");
            }

            var uploadFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "resumes");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            var fileName = resumeUploadDto.File.FileName;
            var filepath = Path.Combine(uploadFolder, Guid.NewGuid().ToString() + Path.GetExtension(fileName));
            var currentUserId = GetCurrentUserId();

            var resume = new Resume
            {
                FilePath = filepath,
                FileName = fileName,
                CreatedBy = currentUserId,
                ModifiedBy = currentUserId,
                ContentType = resumeUploadDto.File.ContentType,
            };

            await _uow.Applicants.ResumeUploadAsync(resume);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Resume uploaded successfully.");
            return Result<int>.Success(resume.Id, "Resume uploaded successfully");
        }

        public Task<Result<int>> UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto)
        {
            throw new NotImplementedException();
        }

        public Task<Result<int>> DeleteApplicantAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
