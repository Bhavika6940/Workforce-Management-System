using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace JobPortal.Application.Services
{
    public class ApplicantService : IApplicantService
    {
        private readonly IUserContextService _userContext;
        private readonly ILogger<ApplicantService> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorageService;
        private readonly IResumeService _resumeService;
        private readonly ICoverLetterService _coverLetterService;
      
        public ApplicantService(IUserContextService userContext, ILogger<ApplicantService> logger, IMapper mapper,
            IUnitOfWork uow, IFileStorageService fileStorageService, IResumeService resumeService, ICoverLetterService coverLetterService)
        {
            _userContext = userContext;
            _logger = logger;
            _mapper = mapper;
            _uow = uow;
            _fileStorageService = fileStorageService;
            _resumeService = resumeService;
            _coverLetterService = coverLetterService;
        }

        #region Applicant related operations 
        public async Task<Result<PaginatedResponse<ApplicantListDto>>> GetAllApplicantsAsync(ApplicantFilterDto applicantFilterDto)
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
        
        public async Task<Result<List<GetAllApplicantDto>>> GetAllApplicantsAsync()
        {
            var applicant = await _uow.Applicants.GetAllApplicantsAsync();

            if (applicant == null)
            {
                _logger.LogWarning("Applicants not found.");
                return Result<List<GetAllApplicantDto>>.Fail("Applicants not found.");
            }

            var result = _mapper.Map<List<GetAllApplicantDto>>(applicant);
            return Result<List<GetAllApplicantDto>>.Success(result, "Applicants retrieved successfully.");
        }

        public async Task<Result<List<JobApplicantLinkDto>>> GetAllLinkedJobApplicantAsync()
        {
            var linkedJobApplicant = await _uow.Applicants.GetByAllLinkedJobApplicants();
            if (linkedJobApplicant == null)
            {
                _logger.LogWarning("Applicants linked to job not found.");
                return Result<List<JobApplicantLinkDto>>.Fail("Applicants linked to job not found.");
            }

            var result = _mapper.Map<List<JobApplicantLinkDto>>(linkedJobApplicant);
            return Result<List<JobApplicantLinkDto>>.Success(result, "All linked job applicants fetched successfully.");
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
            return Result<ApplicantDto>.Success(result, "Applicant profile retrieved successfully");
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

            bool isApplicantLinkedToJob = await _uow.Applicants.IsApplicantLinkedToJobAsync(linkApplicantDto.ApplicantId, linkApplicantDto.JobId);
            if (isApplicantLinkedToJob)
            {
                _logger.LogWarning("Applicant is already linked to the job id : {id} ", linkApplicantDto.JobId);
                return Result<int>.Fail("Applicant is already linked to the job.");
            }

            var currentUserId = _userContext.GetCurrentUserId();
            var jobApplicant = _mapper.Map<ApplicantJobMapping>(linkApplicantDto);
            jobApplicant.CreatedBy = currentUserId;
            jobApplicant.ModifiedBy = currentUserId;
            jobApplicant.StatusCodeId = ApplicationStatusCodes.Applied;

            await _uow.Applicants.LinkApplicantAsync(jobApplicant);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(linkApplicantDto.JobId, "Applicant linked successfully to the job.");
        }

        public async Task<Result<int>> ChangeApplicantStatusAsync(ChangeApplicantStatusDto changeApplicantStatusDto)
        {
            var applicantJobMappings = await _uow.Applicants.GetApplicantJobMappingByApplicantIdAsync(changeApplicantStatusDto.ApplicantId);

            var currentUserId = _userContext.GetCurrentUserId();
            _mapper.Map(changeApplicantStatusDto, applicantJobMappings);
            applicantJobMappings.CreatedBy = currentUserId;
            applicantJobMappings.ModifiedBy = currentUserId;
            applicantJobMappings.StatusCodeId = changeApplicantStatusDto.StatusCodeId;

            _uow.Applicants.ChangeApplicantStatusAsync(applicantJobMappings);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(changeApplicantStatusDto.ApplicantId, "Applicant status changed successfully.");
        }

        public async Task<Result<TrackApplicantDto>> TrackApplicantProgressAsync(int id)
        {
            //Check if applicant details exist with job mapping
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
            bool isEmailIdExists = await _uow.Applicants.isExistingEmailId(createApplicantDto.Email);
            if (isEmailIdExists)
            {
                _logger.LogWarning("Email id already exists for applicant : {email}", createApplicantDto.Email);
                return Result<int>.Fail("Email id already exists for applicant.");
            }

            bool isPhoneExists = await _uow.Applicants.isExistingPhone(createApplicantDto.Phone);
            if (isPhoneExists)
            {
                _logger.LogWarning("Phone number already exists for applicant : {email}", createApplicantDto.Email);
                return Result<int>.Fail("Phone number already exists for applicant");
            }
            
            if (createApplicantDto.Phone == createApplicantDto.AlternatePhone)
            {
                _logger.LogWarning("Phone number and alternate phone number cannot be same for applicant : {email}", createApplicantDto.Email);
                return Result<int>.Fail("Phone and alternate phone number cannot be same");
            }

            //BEGIN TRANSACTION
            await _uow.BeginTransactionAsync();

            var resumeFileUploadDto = new FileUploadDto
            {
                ApplicantId = 0,
                File = createApplicantDto.Resume
            };

            //STEP 1: Add Resume
            var resume = await _resumeService.AddResumeAsync(resumeFileUploadDto);
            if (!resume.IsSuccess)
            {
                _logger.LogWarning(resume.Message);
                return Result<int>.Fail(resume.Message);
            }

            var resumeFilePath = resume.Data.FilePath;
            var coverLetterFilePath = string.Empty;

            try
            {
                var currentUserId = _userContext.GetCurrentUserId();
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
         
                if (createApplicantDto.CoverLetter != null && createApplicantDto.CoverLetter.Length > 0)
                {
                    var coverLetterFileUploadDto = new FileUploadDto
                    {
                        ApplicantId = 0,
                        File = createApplicantDto.CoverLetter
                    };

                    //STEP 2: Add Cover Letter if exist
                    var coverLetter = await _coverLetterService.AddCoverLetterAsync(coverLetterFileUploadDto);
                    if (!coverLetter.IsSuccess)
                    {
                        _logger.LogWarning(coverLetter.Message);
                        return Result<int>.Fail(coverLetter.Message);
                    }
                    coverLetterFilePath = coverLetter.Data.FilePath;

                    applicant.ApplicantCoverLetterMappings = new List<ApplicantCoverLetterMapping>
                    {
                        new ApplicantCoverLetterMapping
                        {
                            CoverLetterId = coverLetter.Data.Id,
                            CreatedBy = currentUserId,
                            ModifiedBy = currentUserId
                        }
                    };
                }

                //STEP 3: Add Applicant
                await _uow.Applicants.AddAsync(applicant);
                await _uow.SaveChangesAsync();

                //COMMIT TRANSACTION
                await _uow.CommitTransactionAsync();
                return Result<int>.Success(applicant.Id, "Applicant created successfully");
            }
            catch (Exception ex)
            {
                //ROLL BACK TRANSACTION
                await _uow.RollbackTransactionAsync();
                if (resumeFilePath != null)
                {
                    _fileStorageService.DeleteFileAsync(resumeFilePath);
                    _logger.LogError($"Deleted orphaned resume file : {resumeFilePath}");
                }

                if(coverLetterFilePath != null)
                {
                    _fileStorageService.DeleteFileAsync(coverLetterFilePath);
                    _logger.LogError($"Deleted orphaned cover letter file : {coverLetterFilePath}");
                }

                _logger.LogError("Add applicant failed : " + ex.Message);
                return Result<int>.Fail(ex.Message);
            }
        }

        public async Task<Result<int>> UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto)
        {
            //Find applicant and get details using id
            var applicant = await _uow.Applicants.GetByIdAsync(updateApplicantDto.Id);

            if (applicant == null)
            {
                _logger.LogWarning("Applicant profile not found in GetById with id : {id}", updateApplicantDto.Id);
                return Result<int>.Fail("Applicant profile not found");
            }

            if(applicant.Email != updateApplicantDto.Email)
            {
                bool isEmailIdExists = await _uow.Applicants.isExistingEmailId(updateApplicantDto.Email);
                if (isEmailIdExists)
                {
                    _logger.LogWarning("Email id already exists for applicant : {email}", updateApplicantDto.Email);
                    return Result<int>.Fail("Email id already exists for applicant.");
                }
            }

            if (applicant.Phone != updateApplicantDto.Phone)
            {
                bool isPhoneExists = await _uow.Applicants.isExistingPhone(updateApplicantDto.Phone);
                if (isPhoneExists)
                {
                    _logger.LogWarning("Phone number already exists for applicant : {email}", updateApplicantDto.Email);
                    return Result<int>.Fail("Phone number already exists for applicant");
                }
            }

            var currentUserId = _userContext.GetCurrentUserId();

            //Update applicant details map with applicant fetched by id 
            _mapper.Map(updateApplicantDto, applicant);
            applicant.ModifiedBy = currentUserId;
            applicant.ModifiedOn = DateTime.Now;

            _uow.Applicants.Update(applicant);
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

            //Check if applicant details exist with job mapping
            var appJobMapping = await _uow.Applicants.TrackApplicantStatusAsync(applicantId);
            if (appJobMapping != null)
            {
                _logger.LogWarning("Applicant is linked to the job cannot delete applicant.");
                return Result<int>.Fail("Applicant is linked to the job cannot delete applicant.");
            }

            var resume = await _uow.Resumes.GetResumeMappingAsync(applicant.Id);
            var filepath = resume.Resume.FilePath;

            //Soft delete applicant
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            applicant.ModifiedBy = currentUserId;
            applicant.ModifiedOn = date;
            applicant.IsDeleted = true;

            //Soft delete resume and mappings
            if (applicant.ApplicantResumeMappings != null)
            {
                foreach (var mapping in applicant.ApplicantResumeMappings)
                {
                    mapping.Resume.IsDeleted = true;
                    mapping.Resume.ModifiedBy = currentUserId;
                    mapping.Resume.ModifiedOn = date;
                    mapping.IsDeleted = true;
                    mapping.ModifiedBy = currentUserId;
                    mapping.ModifiedOn = date;
                }
            }

            //Soft delete cover letter and mappings
            if (applicant.ApplicantCoverLetterMappings != null)
            {
                foreach (var mapping in applicant.ApplicantCoverLetterMappings)
                {
                    mapping.CoverLetter.IsDeleted = true;
                    mapping.ModifiedBy = currentUserId;
                    mapping.ModifiedOn = date;
                    mapping.IsDeleted = true;
                    mapping.ModifiedBy = currentUserId;
                    mapping.ModifiedOn = date;
                }
            }

            _uow.Applicants.Delete(applicant);
            await _uow.SaveChangesAsync();

            //Delete file after record is delete
            _fileStorageService.DeleteFileAsync(filepath);
            return Result<int>.Success(applicant.Id, "Applicant deleted successfully.");
        }

        #endregion

    }
}