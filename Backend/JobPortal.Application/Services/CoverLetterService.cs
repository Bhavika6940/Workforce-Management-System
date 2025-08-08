using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class CoverLetterService : ICoverLetterService
    {
        private readonly ILogger<CoverLetterService> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorageService;
        private readonly IUserContextService _userContext;
        public CoverLetterService(IUserContextService userContext, ILogger<CoverLetterService> logger, IMapper mapper,
            IUnitOfWork uow, IFileStorageService fileStorageService)
        {
            _userContext = userContext;
            _logger = logger;
            _mapper = mapper;
            _uow = uow;
            _fileStorageService = fileStorageService;
        }

        #region CoverLetter related operations
        public async Task<Result<CoverLetter>> AddCoverLetterAsync(FileUploadDto fileUploadDto)
        {
            //Check valid file extension
            bool allowedFileType = _fileStorageService.AllowedFileType(fileUploadDto.File);
            if (!allowedFileType)
            {
                _logger.LogInformation("Invalid file type. Only PDF and Word documents are allowed.");
                return Result<CoverLetter>.Fail("Invalid file type. Only PDF and Word documents are allowed.");
            }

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

            await _uow.CoverLetters.CoverLetterAddAsync(coverLetter);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Cover letter file uploaded successfully.");
            return Result<CoverLetter>.Success(coverLetter, "Cover letter file uploaded successfully.");
        }

        public async Task<Result<int>> UpdateCoverLetterAsync(FileUploadDto fileUploadDto)
        {
            //Check valid file extension
            bool allowedFileType = _fileStorageService.AllowedFileType(fileUploadDto.File);
            if (!allowedFileType)
            {
                _logger.LogInformation("Invalid file type. Only PDF and Word documents are allowed.");
                return Result<int>.Fail("Invalid file type. Only PDF and Word documents are allowed.");
            }

            //Get applicant cover letter mapping using applicant id
            var applicant = await _uow.CoverLetters.GetCoverLetterMappingAsync(fileUploadDto.ApplicantId);
            if (applicant == null)
            {
                _logger.LogWarning("Applicant not found for deleting applicant with Id : {Id}", fileUploadDto.ApplicantId);
                return Result<int>.Fail("Applicant not found.");
            }

            //Save new file details with new GUID and get cover letter file by Id
            var fileResponseDto = await _fileStorageService.SaveFileAsync(fileUploadDto.File, "coverletters");
            var oldFilePath = applicant.CoverLetter.FilePath;
            var coverLetter = await _uow.CoverLetters.CoverLetterGetByIdAsync(applicant.CoverLetterId);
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

            _uow.CoverLetters.CoverLetterUpdateAsync(coverLetter);
            await _uow.SaveChangesAsync();

            _fileStorageService.DeleteFileAsync(oldFilePath);
            _logger.LogInformation("Cover letter file uploaded successfully.");

            return Result<int>.Success(coverLetter.Id, "Cover letter file uploaded successfully.");
        }

        public async Task<Result<FileResponseDto>> GetCoverLetterFileAsync(int applicantId)
        {
            var appCoverLetterMapping = await _uow.CoverLetters.GetCoverLetterMappingAsync(applicantId);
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
