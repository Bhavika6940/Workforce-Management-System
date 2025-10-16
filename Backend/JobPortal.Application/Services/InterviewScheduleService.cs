using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.Interviews;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class InterviewScheduleService : IInterviewScheduleService
    {
        private readonly ILogger<InterviewScheduleService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContext;

        public InterviewScheduleService(ILogger<InterviewScheduleService> logger, IUnitOfWork uow, IUserContextService userContext, IMapper mapper)
        {
            _logger = logger;
            _uow = uow;
            _userContext = userContext;
            _mapper = mapper;
        }

        public async Task<Result<PaginatedResponse<InterviewListDto>>> GetInterviewScheduleAndRoundAsync(InterviewFilterDto interviewFilterDto)
        {
             _logger.LogInformation("Get all interview schedule and round called.");

            var currentUserId = _userContext.GetCurrentUserId();
            var userRole = _userContext.GetUserRole();

            if (userRole.Contains(RoleConstant.Interviewer))
            {
                interviewFilterDto.InterviewerId = currentUserId;
            } 
            else 
            {
                interviewFilterDto.InterviewerId = null;
            }

            var (interviews, totalCount) = await _uow.InterviewSchedules.GetAllWithFilterAsync(interviewFilterDto);
            var interviewsDtos = _mapper.Map<List<InterviewListDto>>(interviews);

            var result = new PaginatedResponse<InterviewListDto>(interviewsDtos, totalCount,
            interviewFilterDto.PageNumber, interviewFilterDto.PageSize);

            if (result == null)
            {
                _logger.LogWarning("Interview schedules and rounds not found");
                return Result<PaginatedResponse<InterviewListDto>>.Fail("Interview schedules and rounds not found");
            }

            return Result<PaginatedResponse<InterviewListDto>>.Success(result, "interview schedules and rounds retrieved successfully.");
        }

        public async Task<Result<InterviewScheduleDto>> GetByApplicantAndJobAsync(RequestInterviewScheduleDto requestInterviewScheduleDto)
        {

            var existingSchedule = await _uow.InterviewSchedules.GetScheduleWithRoundAsync(requestInterviewScheduleDto);

            if (existingSchedule == null)
            {
                _logger.LogWarning("Not found any schedule with applicant id and job id.");
                return Result<InterviewScheduleDto>.Fail("Not found any schedule with applicant id and job id.");
            }

            var result = _mapper.Map<InterviewScheduleDto>(existingSchedule);
            return Result<InterviewScheduleDto>.Success(result, "Interview scheduled with first round created successfully.");
        }

        public async Task<Result<int>> AddInterviewScheduleAsync(CreateInterviewScheduleDto createInterviewScheduleDto)
        {
            //Check if applicant evaluation exists
            var applicantEvaluation = await CheckEvaluationStatus(createInterviewScheduleDto.ApplicantId,
                createInterviewScheduleDto.JobId);

            if (!applicantEvaluation.IsSuccess)
                return Result<int>.Fail(applicantEvaluation.Message);

            var existingSchedule = await _uow.InterviewSchedules.GetScheduleAsync(createInterviewScheduleDto.ApplicantId,
                createInterviewScheduleDto.JobId);

            var date = DateTime.Now;
            var currentUserId = _userContext.GetCurrentUserId();

            if (existingSchedule == null)
            { 
                //BEGIN TRANSACTION  
                await _uow.BeginTransactionAsync();

                try
                {
                    var interviewSchedule = _mapper.Map<InterviewSchedule>(createInterviewScheduleDto);

                    if (createInterviewScheduleDto.InterviewStart < DateTime.Now)
                    {
                        return Result<int>.Fail("Interview schedule start date cannot be in the past.");
                    }

                    if (createInterviewScheduleDto.InterviewEnd < createInterviewScheduleDto.InterviewStart)
                    {
                        return Result<int>.Fail("Interview schedule end date cannot be less than start date.");
                    }

                    interviewSchedule.CreatedBy = currentUserId;
                    interviewSchedule.ModifiedBy = currentUserId;
                    interviewSchedule.ApplicantEvaluationId = applicantEvaluation.Data.Id;

                    //Step 1: Create Interview Schedule
                    await _uow.InterviewSchedules.AddAsync(interviewSchedule);
                    await _uow.SaveChangesAsync();

                    //Step 2: Create Interview Round 1 for the applicant
                    var interviewRound = _mapper.Map<InterviewRound>(createInterviewScheduleDto);
                    interviewRound.InterviewScheduleId = interviewSchedule.Id;
                    interviewRound.InterviewRoundNumber = 1;
                    interviewRound.CreatedBy = currentUserId;
                    interviewRound.ModifiedBy = currentUserId;

                    await _uow.InterviewRounds.AddAsync(interviewRound);
                    await _uow.SaveChangesAsync();

                    //Change Application Status
                    if (interviewRound.Id > 0)
                    {
                        var applicantJobMappings = await _uow.Applicants.GetApplicantJobMappingByApplicantIdAsync(interviewSchedule.ApplicantId);
                        applicantJobMappings.ModifiedBy = currentUserId;
                        applicantJobMappings.ModifiedOn = date;
                        applicantJobMappings.StatusCodeId = ApplicationStatusCodes.Interviewing;
                        _uow.Applicants.ChangeApplicantStatusAsync(applicantJobMappings);
                        await _uow.SaveChangesAsync();
                    }

                    //COMMIT TRANSACTION
                    await _uow.CommitTransactionAsync();
                    return Result<int>.Success(interviewRound.Id, "Interview scheduled with first round created successfully.");
                }
                catch (Exception ex)
                {
                    //ROLL BACK TRANSACTION
                    await _uow.RollbackTransactionAsync();
                    _logger.LogWarning("Error occurred for scheduling interview." + ex);
                    return Result<int>.Fail("Error occurred for scheduling interview.");
                }
            }
            else
            {
                //Create new round if already exists
                var lastRoundNumber = existingSchedule.InterviewRounds
                    .OrderByDescending(r => r.InterviewRoundNumber)
                    .Select(r =>  r.InterviewRoundNumber).FirstOrDefault();

                var interviewRound = _mapper.Map<InterviewRound>(createInterviewScheduleDto);
                interviewRound.InterviewScheduleId = existingSchedule.Id;
                interviewRound.InterviewRoundNumber = lastRoundNumber + 1;
                interviewRound.CreatedBy = currentUserId;
                interviewRound.ModifiedBy = currentUserId;

                await _uow.InterviewRounds.AddAsync(interviewRound);
                await _uow.SaveChangesAsync();
                return Result<int>.Success(interviewRound.Id, "New interview round for existing scheduled created successfully.");
            }
        }

        public async Task<Result<ApplicantEvaluation>> CheckEvaluationStatus(int applicantId, int JobId)
        {
            var applicantEvaluation = await _uow.ApplicantEvaluations.GetByApplicantAndJobAsync(applicantId,
            JobId);

            if (applicantEvaluation == null)
            {
                _logger.LogWarning("Applicant is evaluation can not be found for the applied job.");
                return Result<ApplicantEvaluation>.Fail("Applicant evaluation can not be found for the applied job and applicant.");
            }

            if (applicantEvaluation.StatusCode.Id == ApplicantEvaluationCodes.Pending)
            {
                _logger.LogWarning("Applicant evaluation is still in pending state. Please Contact hiring manager for approval.");
                return Result<ApplicantEvaluation>.Fail("Applicant evaluation is still in pending state. Please Contact hiring manager for approval.");
            }

            if (applicantEvaluation.StatusCode.Id == ApplicantEvaluationCodes.Rejected)
            {
                _logger.LogWarning("The applicant is rejected you cannot schedule the interview for the same applicant and job.");
                return Result<ApplicantEvaluation>.Fail("The applicant is rejected you cannot schedule the interview for the same applicant and job.");
            }

            return Result<ApplicantEvaluation>.Success(applicantEvaluation, "Applicant evaluation fetch successfully.");
        }

        public async Task<Result<int>> AddRoundFeedbackAndRating(AddRoundFeedbackDto addRoundFeedbackDto)
        {
            //Get interview round details
            var interviewRound = await _uow.InterviewRounds.GetByIdAsync(addRoundFeedbackDto.Id);
            
            if(interviewRound == null)
            {
                _logger.LogWarning("Error occurred for updating feedback for interview round.");
                return Result<int>.Fail("Error occurred for updating feedback for interview round.");
            }

            if(interviewRound.Feedback != null || interviewRound.Rating != null)
            {
                _logger.LogWarning("Feedback already submitted for this interview round.");
                return Result<int>.Fail("Feedback already submitted for this interview round.");
            }

            //Map feedback and rating 
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            interviewRound.ModifiedBy = currentUserId;
            interviewRound.ModifiedOn = date;
            interviewRound.StatusCodeId = InterviewRoundCodes.FeedbackSubmitted;

            var result = _mapper.Map(addRoundFeedbackDto, interviewRound);
            _uow.InterviewRounds.Update(result);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(interviewRound.Id, "Feedback and rating added successfully.");
        }

        public async Task<Result<int>> UpdateInterviewRoundAsync(UpdateInterviewRoundDto updateInterviewRoundDto)
        {
            //Get interview round details
            var interviewRound = await _uow.InterviewRounds.GetByIdAsync(updateInterviewRoundDto.Id);
            
            if (interviewRound == null)
            {
                _logger.LogWarning("Record not found for updating interview round.");
                return Result<int>.Fail("Record not found for updating interview round.");
            }

            //Map interview details
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            interviewRound.ModifiedBy = currentUserId;
            interviewRound.ModifiedOn = date;

            var result = _mapper.Map(updateInterviewRoundDto, interviewRound);
            _uow.InterviewRounds.Update(result);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(interviewRound.Id, "Interview round updated successfully.");
        }

        public async Task<Result<int>> DeleteRoundAsync(int id)
        {
            var interviewRound = await _uow.InterviewRounds.GetByIdAsync(id);
            if (interviewRound == null)
            {
                _logger.LogWarning("Record not found for deleting interview round.");
                return Result<int>.Fail("Record not found for deleting interview round.");
            }

            //Soft delete interview round
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            interviewRound.ModifiedBy = currentUserId;
            interviewRound.ModifiedOn = date;
            interviewRound.IsDeleted = true;

            if (interviewRound.InterviewRoundNumber == 1)
            {
                //Soft delete interview schedule
                _logger.LogInformation("Soft deleting interview schedule of round number 1. of id : {interviewScheduleId}", interviewRound.InterviewScheduleId);
                var interviewSchedule = await _uow.InterviewSchedules.GetByIdAsync(interviewRound.InterviewScheduleId);
                interviewSchedule.ModifiedBy = currentUserId;
                interviewSchedule.ModifiedOn = date;
                interviewSchedule.IsDeleted = true;
                _uow.InterviewSchedules.Delete(interviewSchedule);
                await _uow.SaveChangesAsync();

                //Change Application Status Back To Pending
                if (interviewRound.Id > 0)
                {
                    var applicantJobMappings = await _uow.Applicants.GetApplicantJobMappingByApplicantIdAsync(interviewSchedule.ApplicantId);
                    applicantJobMappings.ModifiedBy = currentUserId;
                    applicantJobMappings.ModifiedOn = date;
                    applicantJobMappings.StatusCodeId = ApplicationStatusCodes.Selected;
                    _uow.Applicants.ChangeApplicantStatusAsync(applicantJobMappings);
                   await _uow.SaveChangesAsync();
                }
            }

            _uow.InterviewRounds.Delete(interviewRound);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(interviewRound.Id, "Interview round deleted successfully.");
        }
    }
}
