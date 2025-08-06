using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using Microsoft.Extensions.Logging;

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

        public async Task<Result<ApplicantEvaluationDto>> GetApplicantEvaluationAsync(int applicantId)
        {
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(applicantId);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for applicant applicant Id : {id} ", applicantId);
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

            var currentUserId = _userContext.GetCurrentUserId();
            var applicantEvaluation = _mapper.Map<ApplicantEvaluation>(assignHiringManagerDto);
            applicantEvaluation.CreatedBy = currentUserId;
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.StatusCodeId = InterviewDecisionCodes.Pending;

            await _uow.ApplicantEvaluations.AddAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();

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

            if (updateApplicantEvaluationDto.StatusCodeId == InterviewDecisionCodes.Rejected)
            {
                if (updateApplicantEvaluationDto.RejectionReason != null)
                {
                    _logger.LogWarning("Applicant evaluation rejection reason not entered for id : {id}", updateApplicantEvaluationDto.Id);
                    return Result<int>.Fail("Applicant evaluation rejection reason not entered.");
                }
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

        public async Task<Result<int>> DeleteApplicantEvaluationAsync(int applicantId)
        {
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(applicantId);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for applicant applicant Id : {id} ", applicantId);
                return Result<int>.Fail("Applicant evaluation not found for applicant.");
            }

            //Soft delete applicant evaluations
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.ModifiedOn = date;
            applicantEvaluation.IsDeleted = true;

            _uow.ApplicantEvaluations.DeleteAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(applicantId, "Delete applicant assigned evaluation.");
        }
    }
}
