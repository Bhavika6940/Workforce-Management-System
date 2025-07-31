using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class ApplicantService : IApplicantService
    {
        private readonly ILogger<ApplicantService> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorageService;
        private readonly ICommon _common;
        public ApplicantService(ICommon common, ILogger<ApplicantService> logger, IMapper mapper, 
            IUnitOfWork uow, IFileStorageService fileStorageService) 
        {
            _common = common;
            _logger = logger;
            _mapper = mapper;
            _uow = uow;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<PaginatedResponse<ApplicantListDto>>> GetAllApplicantsAsync(ApplicantFilterDto applicantFilterDto)
        {
            {
                _logger.LogInformation("Get all applicant called.");
                var (applicants, totalCount) = await _uow.Applicants.GetAllWithFilterAsync(applicantFilterDto);
                var applicantDtos = _mapper.Map<List<ApplicantListDto>>(applicants);

                var result = new PaginatedResponse<ApplicantListDto>(applicantDtos, totalCount,
                    applicantFilterDto.PageNumber, applicantFilterDto.PageSize);

                if (result == null)
                {
                    _logger.LogWarning("Applicant not found");
                    return Result<PaginatedResponse<ApplicantListDto>>.Fail("Applicants not found");
                }

                return Result<PaginatedResponse<ApplicantListDto>>.Success(result, "Applicants retrieved successfully.");
            }
        }

        public async Task<Result<ApplicantDto>> GetApplicantByIdAsync(int id)
        {
            var applicant = await _uow.Applicants.GetByIdAsync(id);

            if (applicant == null)
            {
                _logger.LogWarning("Applicant profile not found in GetById with id : {id}", id);
                return Result<ApplicantDto>.Fail("Applicant profile not found");
            }

            var result = _mapper.Map<ApplicantDto>(applicant);
            return Result<ApplicantDto>.Success(result, "Applicant profile retrievd successfully");
        }

        public async Task<Result<int>> LinkApplicantAsync(LinkApplicantDto linkApplicantDto)
        {
            //Check if applicant exists
            var applicant = await _uow.Applicants.GetByIdAsync(linkApplicantDto.ApplicantId);
            if (applicant == null)
            {
                _logger.LogWarning("Applicant profile not found in GetById with id : {id}", linkApplicantDto.ApplicantId);
                return Result<int>.Fail("Applicant profile not found");
            }

            //Check if job exists or is job inactive
            var job = await _uow.Jobs.GetByIdAsync(linkApplicantDto.JobId);
            if (job == null || !job.IsActive)
            {
                _logger.LogWarning("Job not found in GetByUsername with id : {id}", linkApplicantDto.JobId);
                return Result<int>.Fail("Job not found.");
            }

            var currentUserId = _common.GetCurrentUserId();
            var jobApplicant = _mapper.Map<ApplicantJobMapping>(linkApplicantDto);
            jobApplicant.CreatedBy = currentUserId;
            jobApplicant.ModifiedBy = currentUserId;

            await _uow.Applicants.LinkApplicantAsync(jobApplicant);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(linkApplicantDto.JobId, "Applicant linked successfully to the job.");
        }

        public async Task<Result<TrackApplicantDto>> TrackApplicantProgressAsync(int id)
        {
            //Check if applicant details exist with applicants
            var appJobMapping = await _uow.Applicants.TrackApplicantStatusAsync(id);
            
            if (appJobMapping == null)
            {
                _logger.LogWarning("Applicant profile not found in GetById with id : {id}", id);
                return Result<TrackApplicantDto>.Fail("Applicant profile not found");
            }

            var result = _mapper.Map<TrackApplicantDto>(appJobMapping);
            return Result<TrackApplicantDto>.Success(result, "Applicant status tracked successfully.");
        }

        public async Task<Result<int>> AddApplicantAsync(CreateApplicantDto createApplicantDto)
        {
            await _uow.BeginTransactionAsync();
            var resume = await ResumeFileUploadAsync(0, createApplicantDto.Resume);
            //Add applicant details map with resume
            if (!resume.IsSuccess)
            {
                _logger.LogWarning("Resume file upload failed");
                return Result<int>.Fail("Resume file upload failed.");
            }

            try
            {
                var currentUserId = _common.GetCurrentUserId();
                var applicant = _mapper.Map<Applicant>(createApplicantDto);
                applicant.CreatedBy = currentUserId;
                applicant.ModifiedBy = currentUserId;
                applicant.ApplicantResumeMappings = new List<ApplicantResumeMapping>
                {
                    new ApplicantResumeMapping
                    {
                        ResumeId = resume.Data.Id,
                        CreatedBy = currentUserId,
                        ModifiedBy = currentUserId,
                    }
                };

                await _uow.Applicants.AddAsync(applicant);
                await _uow.SaveChangesAsync();

                await _uow.CommitTransactionAsync();
                return Result<int>.Success(applicant.Id, "Applicant created successfully");
            }
            catch(Exception ex)
            {
                await _uow.RollbackTransactionAsync();
                if(resume != null && File.Exists(resume.Data.FilePath))
                {
                    File.Delete(resume.Data.FilePath);
                    _logger.LogError($"Deleted orphaned resume file : {resume.Data.FilePath}");
                }

                _logger.LogError("Add applicant failed : " +  ex.Message);
                return Result<int>.Fail(ex.Message);
            }
        }

        public async Task<Result<int>> UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto)
        {
            //Fing applicant and get details using id
            var applicant = await _uow.Applicants.GetByIdAsync(updateApplicantDto.Id);

            if (applicant == null)
            {
                _logger.LogWarning("Applicant profile not found in GetById with id : {id}", updateApplicantDto.Id);
                return Result<int>.Fail("Applicant profile not found");
            }

            var currentUserId = _common.GetCurrentUserId();

            //Update applicant details map with applicant fetched by id 
           _mapper.Map(updateApplicantDto, applicant);
            applicant.ModifiedBy = currentUserId;
            applicant.ModifiedOn = DateTime.Now; 

            _uow.Applicants.UpdateAsync(applicant);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(applicant.Id, "Applicant updated successfully.");
        }

        public async Task<Result<int>> DeleteApplicantAsync(int applicantId)
        {
            //Get user by applicant id and check if exists
            var applicant = await _uow.Applicants.GetByIdAsync(applicantId);
            if (applicant == null)
            {
                _logger.LogWarning("Applicant not found for deleting applicant with Id : {Id}", applicantId);
                return Result<int>.Fail("Applicant not found.");
            }

            _uow.Applicants.DeleteAsync(applicant);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(applicant.Id, "Applicant deleted successfully.");
        }

        public async Task<Result<Resume>> ResumeFileUploadAsync(int applicantId, IFormFile uploadfile)
        {
            var currentUserId = _common.GetCurrentUserId();
            var file = await _fileStorageService.SaveFileAsync(uploadfile, "resumes");

            var resume = new Resume
            {
                Id = applicantId,
                FilePath = file.FilePath,
                FileName = file.FileName,
                CreatedBy = currentUserId,
                ModifiedBy = currentUserId,
                ContentType = file.ContentType,
            };

            if (applicantId == 0)
                await _uow.Applicants.ResumeAddAsync(resume);
            else
                _uow.Applicants.ResumeUpdateAsync(resume);

            await _uow.SaveChangesAsync();

            _logger.LogInformation("Resume file uploaded successfully.");
            return Result<Resume>.Success(resume, "Resume file uploaded successfully");
        }

        public async Task<Result<int>> UploadAsync(FileUploadDto fileUploadDto)
        {
            var currentUserId = _common.GetCurrentUserId();
            var applicant = _uow.Applicants.GetByIdAsync(fileUploadDto.ApplicantId);

            if (fileUploadDto.Type.Contains("resume"))
            {
                var resume = await ResumeFileUploadAsync(applicant.Id, fileUploadDto.File);

                _logger.LogInformation("files uploaded successfully.");
                return Result<int>.Success(resume.Data.Id, "files uploaded successfully");
            }
          
            return Result<int>.Fail("Upload file failed.");
        }

        public async Task<Result<FileResponseDto>> GetFileAsync(FileDto fileDto)
        {
            if (fileDto.fileType.Contains("resume"))
            {
                var appResumeMapping = await _uow.Applicants.GetResumeFileAsync(fileDto.ApplicantId);

                if(appResumeMapping != null)
                {
                    var result = _mapper.Map<FileResponseDto>(appResumeMapping.Resume);
                    _logger.LogInformation("files fetched successfully.");
                    return Result<FileResponseDto>.Success(result, "files fetched successfully");
                }    
            }

            return Result<FileResponseDto>.Fail("File fetch failed.");
        }
    }
}
