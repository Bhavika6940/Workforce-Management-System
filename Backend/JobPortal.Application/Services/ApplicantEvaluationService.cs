using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace JobPortal.Application.Services
{
    public class ApplicantEvaluationService : IApplicantEvaluationService
    {
        private readonly ILogger<ApplicantEvaluationService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContext;
        
        public ApplicantEvaluationService(ILogger<ApplicantEvaluationService> logger, IUnitOfWork uow, IMapper mapper, IUserContextService userContext)
        {
            _logger = logger;
            _uow = uow;
            _mapper = mapper;
            _userContext = userContext;
        }

        public async Task<Result<PaginatedResponse<ApplicantEvaluationDto>>> GetAllApplicantEvaluationAsync(ApplicantEvaluationFilterDto applicantEvaluationFilterDto)
        {
            _logger.LogInformation("Get all applicant evaluations called.");
            var currentUserId = _userContext.GetCurrentUserId();
            var userRole = _userContext.GetUserRole();

            if (userRole.Contains(RoleConstant.HiringManager))
            {
                applicantEvaluationFilterDto.HiringManagerId = currentUserId;
            }
            else
            {
                applicantEvaluationFilterDto.HiringManagerId = null;
            }

            var (applicantsEvaluations, totalCount) = await _uow.ApplicantEvaluations.GetAllWithFilterAsync(applicantEvaluationFilterDto);
            var applicantsEvaluationDtos = _mapper.Map<List<ApplicantEvaluationDto>>(applicantsEvaluations);

            var result = new PaginatedResponse<ApplicantEvaluationDto>(applicantsEvaluationDtos, totalCount,
                applicantEvaluationFilterDto.PageNumber, applicantEvaluationFilterDto.PageSize);

            if (result == null)
            {
                _logger.LogWarning("Applicant not found");
                return Result<PaginatedResponse<ApplicantEvaluationDto>>.Fail("Applicants not found");
            }

            return Result<PaginatedResponse<ApplicantEvaluationDto>>.Success(result, "Applicants retrieved successfully.");
        }
        
        public async Task<Result<List<EvaluatedApplicantDto>>> GetAllEvaluatedApplicantAsync()
        {
            var evaluatedApplicants = await _uow.ApplicantEvaluations.GetByAllEvaluatedApplicants();
            if (evaluatedApplicants == null)
            {
                _logger.LogWarning("Evaluated applicants not found.");
                return Result<List<EvaluatedApplicantDto>>.Fail("Evaluated applicants not found.");
            }

            var result = _mapper.Map<List<EvaluatedApplicantDto>>(evaluatedApplicants);
            return Result<List<EvaluatedApplicantDto>>.Success(result, "All evaluated applicants fetched successfully.");
        }

        public async Task<Result<ApplicantEvaluationDto>> GetApplicantEvaluationAsync(int id)
        {
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(id);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for Id : {id} ", id);
                return Result<ApplicantEvaluationDto>.Fail("Applicant evaluation not found for applicant.");
            }

            var result = _mapper.Map<ApplicantEvaluationDto>(applicantEvaluation);
            return Result<ApplicantEvaluationDto>.Success(result, "Get applicant fetched successfully.");
        }

        public async Task<Result<int>> AssignHiringManagerAsync(AssignHiringManagerDto assignHiringManagerDto)
        {
            bool isApplicantLinkedToJob = await _uow.ApplicantEvaluations.IsApplicantLinkedToJobAsync(assignHiringManagerDto.ApplicantId, assignHiringManagerDto.JobId);
            if (!isApplicantLinkedToJob)
            {
                _logger.LogWarning("Applicant is not linked to the same job id : {id} ", assignHiringManagerDto.JobId);
                return Result<int>.Fail("Applicant is not linked to the same job.");
            }

            bool isApplicantEvaluationsExistsAsync = await _uow.ApplicantEvaluations.IsApplicantEvaluationsExistsAsync(assignHiringManagerDto.ApplicantId, assignHiringManagerDto.JobId);
            if (isApplicantEvaluationsExistsAsync)
            {
                _logger.LogWarning("Applicant evaluation already exists for same job id : {id} ", assignHiringManagerDto.JobId);
                return Result<int>.Fail("Applicant evaluation already exists for same job id.");
            }

            var date = DateTime.Now;
            var currentUserId = _userContext.GetCurrentUserId();
            var applicantEvaluation = _mapper.Map<ApplicantEvaluation>(assignHiringManagerDto);
            applicantEvaluation.CreatedBy = currentUserId;
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.StatusCodeId = ApplicantEvaluationCodes.Pending;

            await _uow.ApplicantEvaluations.AddAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();

            //Change Application Status
            if (applicantEvaluation.Id > 0)
            {
                var applicantJobMappings = await _uow.Applicants.GetApplicantJobMappingByApplicantIdAsync(applicantEvaluation.ApplicantId);
                applicantJobMappings.ModifiedBy = currentUserId;
                applicantJobMappings.ModifiedOn = date;
                applicantJobMappings.StatusCodeId = ApplicationStatusCodes.EvaluationPending;
                _uow.Applicants.ChangeApplicantStatusAsync(applicantJobMappings);
                await _uow.SaveChangesAsync();
            }

            return Result<int>.Success(applicantEvaluation.Id, "Applicant assigned to hiring manager successfully.");
        }

        public async Task<Result<int>> UpdateApplicantEvaluationAsync(UpdateApplicantEvaluationDto updateApplicantEvaluationDto)
        {
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(updateApplicantEvaluationDto.Id);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for applicant applicant Id : {id} ", updateApplicantEvaluationDto.Id);
                return Result<int>.Fail("Applicant evaluation not found for applicant.");
            }

            if (applicantEvaluation.StatusCodeId == ApplicantEvaluationCodes.Rejected 
                || applicantEvaluation.StatusCodeId == ApplicantEvaluationCodes.Selected)
            {
                _logger.LogWarning("Applicant is already selected / rejected you cannot update details : {id} ", updateApplicantEvaluationDto.Id);
                return Result<int>.Fail("Applicant is already selected / rejected you cannot update details.");
            }

            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;

            _mapper.Map(updateApplicantEvaluationDto, applicantEvaluation);
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.ModifiedOn = date;

            _uow.ApplicantEvaluations.UpdateAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(updateApplicantEvaluationDto.Id, "Update applicant assigned evaluation.");
        }

        public async Task<Result<int>> ChangeApplicantEvaluationStatusAsync(ChangeApplicantEvaluationStatusDto changeApplicantEvaluationStatusDto)
        {
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(changeApplicantEvaluationStatusDto.Id);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for applicant applicant Id : {id} ", changeApplicantEvaluationStatusDto.Id);
                return Result<int>.Fail("Applicant evaluation not found for applicant.");
            }

            if (applicantEvaluation.StatusCodeId == ApplicantEvaluationCodes.Rejected)
            {
                _logger.LogWarning("Applicant is already rejected : {id} ", changeApplicantEvaluationStatusDto.Id);
                return Result<int>.Fail("This applicant has already been rejected. You cannot change the status of a rejected applicant.");
            }

            if (changeApplicantEvaluationStatusDto.StatusCodeId == ApplicantEvaluationCodes.Rejected)
            {
                if (changeApplicantEvaluationStatusDto.RejectionReason == null)
                {
                    _logger.LogWarning("Applicant evaluation rejection reason not entered for id : {id}", changeApplicantEvaluationStatusDto.Id);
                    return Result<int>.Fail("Applicant evaluation rejection reason not entered.");
                }
            }

            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;

            _mapper.Map(changeApplicantEvaluationStatusDto, applicantEvaluation);
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.ModifiedOn = date;

            _uow.ApplicantEvaluations.UpdateAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();

            //Change Application Status
            if (applicantEvaluation.Id > 0)
            {
                var applicantJobMappings = await _uow.Applicants.GetApplicantJobMappingByApplicantIdAsync(applicantEvaluation.ApplicantId);
                applicantJobMappings.ModifiedBy = currentUserId;
                applicantJobMappings.ModifiedOn = date;

                if (changeApplicantEvaluationStatusDto.StatusCodeId == ApplicantEvaluationCodes.Selected)
                {
                    applicantJobMappings.StatusCodeId = ApplicationStatusCodes.Selected;
                }
                if (changeApplicantEvaluationStatusDto.StatusCodeId == ApplicantEvaluationCodes.Rejected)
                {
                    applicantJobMappings.StatusCodeId = ApplicationStatusCodes.Rejected;
                }
                if (changeApplicantEvaluationStatusDto.StatusCodeId == ApplicantEvaluationCodes.Pending)
                {
                    applicantJobMappings.StatusCodeId = ApplicationStatusCodes.EvaluationPending;
                }
                _uow.Applicants.ChangeApplicantStatusAsync(applicantJobMappings);
                await _uow.SaveChangesAsync();
            }

            return Result<int>.Success(changeApplicantEvaluationStatusDto.Id, "Status Changed successfully.");
        }

        public async Task<Result<int>> DeleteApplicantEvaluationAsync(int id)
        {
            //Check if applicant evaluation exist
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(id);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for Id : {id} ", id);
                return Result<int>.Fail("Applicant evaluation not found for applicant.");
            }

            //Check if applicant evaluation is linked to interview schedule
            bool IsAppEvalLinked = await _uow.InterviewSchedules.IsAppEvaluationLinkedToIntSchedules(applicantEvaluation.Id);
            if (IsAppEvalLinked)
            {
                _logger.LogWarning("Cannot delete the applicant evaluation as interview is schedule with applicant evaluation id : {id} ", id);
                return Result<int>.Fail("Cannot delete the applicant evaluation as interview is schedule with this id.");
            }

            //Soft delete applicant evaluations
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.ModifiedOn = date;
            applicantEvaluation.IsDeleted = true;

            _uow.ApplicantEvaluations.DeleteAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(id, "Delete applicant assigned evaluation.");
        }
    }
}
