using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class ResumeService : IResumeService
    {
        private readonly ILogger<ApplicantService> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorageService;
        private readonly IUserContextService _userContext;
        public ResumeService(IUserContextService userContext, ILogger<ApplicantService> logger, IMapper mapper,
            IUnitOfWork uow, IFileStorageService fileStorageService)
        {
            _userContext = userContext;
            _logger = logger;
            _mapper = mapper;
            _uow = uow;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<Resume>> AddResumeAsync(FileUploadDto fileUploadDto)
        {
            //Check valid file extension
            bool allowedFileType = _fileStorageService.AllowedFileType(fileUploadDto.File);
            if (!allowedFileType)
            {
                _logger.LogInformation("Invalid file type. Only PDF and Word documents are allowed.");
                return Result<Resume>.Fail("Invalid file type. Only PDF and Word documents are allowed.");
            }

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

            await _uow.Resumes.ResumeAddAsync(resume);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Resume file uploaded successfully.");
            return Result<Resume>.Success(resume, "Resume file uploaded successfully.");
        }

        public async Task<Result<int>> UpdateResumeAsync(FileUploadDto fileUploadDto)
        {
            //Check valid file extension
            bool allowedFileType = _fileStorageService.AllowedFileType(fileUploadDto.File);
            if (!allowedFileType)
            {
                _logger.LogInformation("Invalid file type. Only PDF and Word documents are allowed.");
                return Result<int>.Fail("Invalid file type. Only PDF and Word documents are allowed.");
            }

            //Get applicant resume mapping using applicant id
            var applicant = await _uow.Resumes.GetResumeMappingAsync(fileUploadDto.ApplicantId);
            if (applicant == null)
            {
                _logger.LogWarning("Applicant not found for deleting applicant with Id : {Id}", fileUploadDto.ApplicantId);
                return Result<int>.Fail("Applicant not found.");
            }

            //Save new file details with new GUID and get resume file by Id
            var fileResponseDto = await _fileStorageService.SaveFileAsync(fileUploadDto.File, "resumes");
            var oldFilePath = applicant.Resume.FilePath;
            var resume = await _uow.Resumes.ResumeGetByIdAsync(applicant.ResumeId);
            if (resume == null)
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

            _uow.Resumes.ResumeUpdateAsync(resume);
            await _uow.SaveChangesAsync();

            _fileStorageService.DeleteFileAsync(oldFilePath);
            _logger.LogInformation("Resume file uploaded successfully.");

            return Result<int>.Success(resume.Id, "Resume file uploaded successfully.");
        }

        public async Task<Result<FileResponseDto>> GetResumeFileAsync(int applicantId)
        {
            var appResumeMapping = await _uow.Resumes.GetResumeMappingAsync(applicantId);
            if(appResumeMapping == null || appResumeMapping.Resume == null || appResumeMapping.Applicant == null)
            {
                _logger.LogInformation("File Not Found.");
                return Result<FileResponseDto>.Fail("File Not Found.");
            }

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

    }
}
