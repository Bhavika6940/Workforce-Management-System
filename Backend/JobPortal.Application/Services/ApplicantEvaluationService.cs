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
        private readonly ICommon _common;
        
        public ApplicantEvaluationService(ILogger<ApplicantEvaluationService> logger, IUnitOfWork uow, IMapper mapper, ICommon common)
        {
            _logger = logger;
            _uow = uow;
            _mapper = mapper;
            _common = common;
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

            var currentUserId = _common.GetCurrentUserId();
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
            bool isApplicantLinkedToJob = await _uow.ApplicantEvaluations.IsApplicantLinkedToJobAsync(updateApplicantEvaluationDto.ApplicantId, updateApplicantEvaluationDto.JobId);
            if (!isApplicantLinkedToJob)
            {
                _logger.LogWarning("Applicant is not linked to the same job id : {id} ", updateApplicantEvaluationDto.JobId);
                return Result<int>.Fail("Applicant is not linked to the same job.");
            }

            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByIdAsync(updateApplicantEvaluationDto.ApplicantId);
            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant evaluation not found for applicant applicant Id : {id} ", updateApplicantEvaluationDto.ApplicantId);
                return Result<int>.Fail("Applicant evaluation not found for applicant.");
            }

            var currentUserId = _common.GetCurrentUserId();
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
            var currentUserId = _common.GetCurrentUserId();
            var date = DateTime.Now;
            applicantEvaluation.ModifiedBy = currentUserId;
            applicantEvaluation.ModifiedOn = date;
            applicantEvaluation.IsActive = false;
            applicantEvaluation.IsDeleted = true;

            _uow.ApplicantEvaluations.DeleteAsync(applicantEvaluation);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(applicantId, "Delete applicant assigned evaluation.");
        }
    }
}
