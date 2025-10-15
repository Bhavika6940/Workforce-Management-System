using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Education;
using JobPortal.Application.Interfaces.Educations;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class EducationService : IEducationService
    {
        private readonly ILogger<EducationService> _logger;
        private readonly IUserContextService _userContextContext;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public EducationService(ILogger<EducationService> logger, IUserContextService userContext, IUnitOfWork uow, IMapper mapper)
        {
            _logger = logger;
            _userContextContext = userContext;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<Result<List<EducationDto>>> GetByApplicantIdAsync(int applicantId)
        {
            //Find education data using id
            var education = await _uow.Educations.GetByApplicantIdAsync(applicantId);
            if (education == null || education.Count == 0)
            {
                _logger.LogWarning("Education not found in GetByApplicantId with id : {applicantId}", applicantId);
                return Result<List<EducationDto>>.Fail("Education not found");
            }

            //Map education and roles with id and name
            var result = _mapper.Map<List<EducationDto>>(education);
            return Result<List<EducationDto>>.Success(result, "Education by applicant id retrieved successfully.");
        }

        public async Task<Result<EducationDto>> GetByEducationIdAsync(int id)
        {
            //Find education data using id
            var education = await _uow.Educations.GetByIdAsync(id);
            if (education == null)
            {
                _logger.LogWarning("Education not found in GetByEducationId with id : {id}", id);
                return Result<EducationDto>.Fail("Education not found");
            }

            //Map education and roles with id and name
            var result = _mapper.Map<EducationDto>(education);
            return Result<EducationDto>.Success(result, "Education by education id retrieved successfully.");
        }

        public async Task<Result<int>> AddEducationAsync(CreateEducationDto createEducationDto)
        {
            //Find same education type exist
            bool existingEducation = await _uow.Educations.GetByEducationTypeAsync(createEducationDto.ApplicantId, createEducationDto.EducationCodeId);
            if (existingEducation)
            {
                _logger.LogWarning("Same education type already exist for the applicant : {EducationType}", createEducationDto.ApplicantId);
                return Result<int>.Fail("Same education type already exist for the applicant.");
            }

            //Add current education details and encrypt password  
            var currentUserId = _userContextContext.GetCurrentUserId();
            var education = _mapper.Map<Education>(createEducationDto);
            education.CreatedBy = currentUserId;
            education.ModifiedBy = currentUserId;
            education.ApplicantEducationMappings = new List<ApplicantEducationMapping>
            {
                new ApplicantEducationMapping
                {
                    ApplicantId = createEducationDto.ApplicantId,
                    EducationCodeId = createEducationDto.EducationCodeId,
                    CreatedBy = currentUserId,
                    ModifiedBy = currentUserId,
                }
            };
            await _uow.Educations.AddAsync(education);
            await _uow.SaveChangesAsync();
     
            return Result<int>.Success(education.Id, "Education added successfully.");
        }

        public async Task<Result<int>> UpdateEducationAsync(UpdateEducationDto updateEducationDto)
        {
            //Find education data using id
            var education = await _uow.Educations.GetByIdAsync(updateEducationDto.Id);
            if (education == null)
            {
                _logger.LogWarning("Education not found while updating education with Id : {Id}", updateEducationDto.Id);
                return Result<int>.Fail("Education not found");
            }
            _mapper.Map(updateEducationDto, education);

            //Add current education details
            var currentUserId = _userContextContext.GetCurrentUserId();
            var date = DateTime.Now;

            education.ModifiedBy = currentUserId;
            education.ModifiedOn = date;

            _uow.Educations.Update(education);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(education.Id, "Education updated successfully.");
        }

        public async Task<Result<int>> DeleteEducationAsync(int educationId)
        {
            //Get education by education id and check if exists
            var education = await _uow.Educations.GetByIdAsync(educationId);
            if (education == null)
            {
                _logger.LogWarning("Education not found for deleting education with Id : {Id}", educationId);
                return Result<int>.Fail("Education not found");
            }

            //Soft delete education
            var currentUserId = _userContextContext.GetCurrentUserId();
            var date = DateTime.Now;
            education.ModifiedBy = currentUserId;
            education.ModifiedOn = date;
            education.IsDeleted = true;

            //Delete education applicant mapping as well
            foreach (var mapping in education.ApplicantEducationMappings)
            {
                mapping.IsDeleted = true;
                mapping.ModifiedBy = currentUserId;
                mapping.ModifiedOn = date;
            }

            _uow.Educations.Delete(education);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(education.Id, "Education deleted successfully.");
        }
    }
}