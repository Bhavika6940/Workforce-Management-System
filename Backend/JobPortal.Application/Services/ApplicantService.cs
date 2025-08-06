using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class ApplicantService : IApplicantService
    {
        private readonly ILogger<ApplicantService> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorageService;
        private readonly IUserContextService _userContext;
        public ApplicantService(IUserContextService userContext, ILogger<ApplicantService> logger, IMapper mapper,
            IUnitOfWork uow, IFileStorageService fileStorageService)
        {
            _userContext = userContext;
            _logger = logger;
            _mapper = mapper;
            _uow = uow;
            _fileStorageService = fileStorageService;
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

            bool isApplicantLinkedToJob = await _uow.Applicants.IsApplicantLinkedToJobAsync(linkApplicantDto.ApplicantId, linkApplicantDto.JobId);
            if (isApplicantLinkedToJob)
            {
                _logger.LogWarning("Applicant is already linked to the same job id : {id} ", linkApplicantDto.JobId);
                return Result<int>.Fail("Applicant is already linked to the same job.");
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
            //BEGIN TRANSACTION
            await _uow.BeginTransactionAsync();

            var resumeFileUploadDto = new FileUploadDto
            {
                ApplicantId = 0,
                File = createApplicantDto.Resume
            };


            //STEP 1: Add Resume
            var resume = await AddResumeAsync(resumeFileUploadDto);
            var resumefilePath = resume.Data.FilePath;
            var coverLetterFilePath = string.Empty;

            //Add applicant details map with resume
            if (!resume.IsSuccess)
            {
                _logger.LogWarning("Resume file upload failed");
                return Result<int>.Fail("Resume file upload failed.");
            }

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
                        File = createApplicantDto.Resume
                    };

                    //STEP 2: Add Cover letter if exist
                    var coverLetter = await AddCoverLetterAsync(coverLetterFileUploadDto);
                    coverLetterFilePath = coverLetter.Data.FilePath;

                    if (!coverLetter.IsSuccess)
                    {
                        _logger.LogWarning("Resume file upload failed");
                        return Result<int>.Fail("Resume file upload failed.");
                    }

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

                //STEP 3: Add applicant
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
                if (resumefilePath != null)
                {
                    _fileStorageService.DeleteFileAsync(resumefilePath);
                    _logger.LogError($"Deleted orphaned resume file : {resumefilePath}");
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
            //Fing applicant and get details using id
            var applicant = await _uow.Applicants.GetByIdAsync(updateApplicantDto.Id);

            if (applicant == null)
            {
                _logger.LogWarning("Applicant profile not found in GetById with id : {id}", updateApplicantDto.Id);
                return Result<int>.Fail("Applicant profile not found");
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

            var resume = await _uow.Applicants.GetResumeMappingAsync(applicant.Id);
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

        #region Resume related operations
        public async Task<Result<Resume>> AddResumeAsync(FileUploadDto fileUploadDto)
        {
            var currentUserId = _userContext.GetCurrentUserId();
            var file = await _fileStorageService.SaveFileAsync(fileUploadDto.File, "resumes");
            
            var resume = new Resume
            {
                FilePath = file.FilePath,
                FileName = file.FileName,
                CreatedBy = currentUserId,
                ModifiedBy = currentUserId,
                ContentType = file.ContentType,
            };

            await _uow.Applicants.ResumeAddAsync(resume);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Resume file uploaded successfully.");
            return Result<Resume>.Success(resume, "Resume file uploaded successfully.");
        }

        public async Task<Result<int>> UpdateResumeAsync(FileUploadDto fileUploadDto)
        {
            //Get applicant resume mapping using applicant id
            var applicant = await _uow.Applicants.GetResumeMappingAsync(fileUploadDto.ApplicantId);
            if (applicant == null)
            {
                _logger.LogWarning("Applicant not found for deleting applicant with Id : {Id}", fileUploadDto.ApplicantId);
                return Result<int>.Fail("Applicant not found.");
            }

            //Save new file details with new GUID and get resume file by Id
            var fileResponseDto = await _fileStorageService.SaveFileAsync(fileUploadDto.File, "resumes");
            var oldFilePath = applicant.Resume.FilePath;
            var resume = await _uow.Applicants.ResumeGetByIdAsync(applicant.ResumeId);
            if(resume == null)
            {
                _logger.LogWarning("Resume not found for ID : {resumeId}", applicant.ResumeId);
                return Result<int>.Fail("Resume not found for the applicant");
            }

            //Map resume to FileResponseDto and apply modified date and current user id
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            _mapper.Map(fileResponseDto, resume);
            resume.Id = applicant.ResumeId;
            resume.ModifiedBy = currentUserId;
            resume.ModifiedOn = date;

            _uow.Applicants.ResumeUpdateAsync(resume);
            await _uow.SaveChangesAsync();

            _fileStorageService.DeleteFileAsync(oldFilePath);
            _logger.LogInformation("Resume file uploaded successfully.");

            return Result<int>.Success(resume.Id, "Resume file uploaded successfully.");
        }

        public async Task<Result<FileResponseDto>> GetResumeFileAsync(int applicantId)
        {
            var appResumeMapping = await _uow.Applicants.GetResumeMappingAsync(applicantId);
            var resume = appResumeMapping.Resume;
            var applicant = appResumeMapping.Applicant;

            if (appResumeMapping != null)
            {
                var result = await _fileStorageService.GetFileAsync(resume.FileName, resume.FilePath);
                result.FileName = $"{applicant.FirstName}_{applicant.MiddleName}_{applicant.LastName}_resume";
                _logger.LogInformation("File fetched successfully.");
                return Result<FileResponseDto>.Success(result, "File fetched successfully.");
            }

            _logger.LogError("File fetched failed.");
            return Result<FileResponseDto>.Fail("File fetch failed.");
        }

        #endregion

        #region CoverLetter related operations
        public async Task<Result<CoverLetter>> AddCoverLetterAsync(FileUploadDto fileUploadDto)
        {
            var currentUserId = _userContext.GetCurrentUserId();
            var file = await _fileStorageService.SaveFileAsync(fileUploadDto.File, "coverletters");

            var coverLetter = new CoverLetter
            {
                FilePath = file.FilePath,
                FileName = file.FileName,
                CreatedBy = currentUserId,
                ModifiedBy = currentUserId,
                ContentType = file.ContentType,
            };

            await _uow.Applicants.CoverLetterAddAsync(coverLetter);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Cover letter file uploaded successfully.");
            return Result<CoverLetter>.Success(coverLetter, "Cover letter file uploaded successfully.");
        }

        public async Task<Result<int>> UpdateCoverLetterAsync(FileUploadDto fileUploadDto)
        {
            //Get applicant cover letter mapping using applicant id
            var applicant = await _uow.Applicants.GetCoverLetterMappingAsync(fileUploadDto.ApplicantId);
            if (applicant == null)
            {
                _logger.LogWarning("Applicant not found for deleting applicant with Id : {Id}", fileUploadDto.ApplicantId);
                return Result<int>.Fail("Applicant not found.");
            }

            //Save new file details with new GUID and get cover letter file by Id
            var fileResponseDto = await _fileStorageService.SaveFileAsync(fileUploadDto.File, "coverletters");
            var oldFilePath = applicant.CoverLetter.FilePath;
            var coverLetter = await _uow.Applicants.CoverLetterGetByIdAsync(applicant.CoverLetterId);
            if (coverLetter == null)
            {
                _logger.LogWarning("Cover letter not found for ID : {coverletterId}", applicant.CoverLetterId);
                return Result<int>.Fail("Cover letter not found for the applicant");
            }

            //Map cover letter to FileResponseDto and apply modified date and current user id
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            _mapper.Map(fileResponseDto, coverLetter);
            coverLetter.Id = applicant.CoverLetterId;
            coverLetter.ModifiedBy = currentUserId;
            coverLetter.ModifiedOn = date;

            _uow.Applicants.CoverLetterUpdateAsync(coverLetter);
            await _uow.SaveChangesAsync();

            _fileStorageService.DeleteFileAsync(oldFilePath);
            _logger.LogInformation("Cover letter file uploaded successfully.");

            return Result<int>.Success(coverLetter.Id, "Cover letter file uploaded successfully.");
        }

        public async Task<Result<FileResponseDto>> GetCoverLetterFileAsync(int applicantId)
        {
            var appCoverLetterMapping = await _uow.Applicants.GetCoverLetterMappingAsync(applicantId);
            var coverLetter = appCoverLetterMapping.CoverLetter;
            var applicant = appCoverLetterMapping.Applicant;

            if (appCoverLetterMapping != null)
            {
                var result = await _fileStorageService.GetFileAsync(coverLetter.FileName, coverLetter.FilePath);
                result.FileName = $"{applicant.FirstName}_{applicant.MiddleName}_{applicant.LastName}_coverletter";
                _logger.LogInformation("File fetched successfully.");
                return Result<FileResponseDto>.Success(result, "File fetched successfully.");
            }

            _logger.LogError("File fetched failed.");
            return Result<FileResponseDto>.Fail("File fetch failed.");
        }

        #endregion
    }
}