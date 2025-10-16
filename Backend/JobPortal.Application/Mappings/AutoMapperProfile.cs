using AutoMapper;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.DTOs.Education;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Application.DTOs.Menus;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.DTOs.User;
using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.MasterCodes;
using JobPortal.Domain.Entities.Menus;
using JobPortal.Domain.Entities.Roles;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //User Mappings
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoleMapping.Select(urm => new RoleDto { Id = urm.Role.Id, Name = urm.Role.Name, DisplayName = urm.Role.DisplayName }).ToList()));
            CreateMap<User, UserListDto>()
                .ForMember(dest => dest.RoleNames, opt => opt.MapFrom(src => src.UserRoleMapping.Select(ur => ur.Role.DisplayName).ToList()));
            CreateMap<User, GetAllUsersDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            //Role Mappings
            CreateMap<CreateRoleDto, Role>();
            CreateMap<UpdateRoleDto, Role>();
            CreateMap<Role, RoleDto>().ForMember(dest => dest.Permissions,
              opt => opt.MapFrom(src => src.RolePermissionMapping.Select(
              urm => new PermissionWithStatusDto
              {
                  PermissionId = urm.PermissionId,
                  Name = ExtractPrefix(urm.Permission.Name),
                  DisplayName = urm.Permission.DisplayName,
                  IsActive = urm.IsActive
              }).ToList()));
            CreateMap<Role, RoleListDto>().ForMember(dest => dest.Permissions,
              opt => opt.MapFrom(src => src.RolePermissionMapping.Select(urm => new PermissionWithStatusDto
              {
                  PermissionId = urm.PermissionId,
                  Name = ExtractPrefix(urm.Permission.Name),
                  DisplayName = urm.Permission.DisplayName,
                  IsActive = urm.IsActive
              }).ToList()));

            //Master Code Mappings
            CreateMap<CreateMasterCodeDto, MasterCode>();
            CreateMap<UpdateMasterCodeDto, MasterCode>();
            CreateMap<MasterCode, MasterCodeDto>();
            CreateMap<MasterCode, MasterCodeListDto>();

            //Menu Mappings
            CreateMap<Menu, MenuDto>().ForMember(dest => dest.ChildMenus,
                opt => opt.MapFrom(src => src.ChildMenus.Any() ? src.ChildMenus.OrderBy(c => c.SortOrder) : null));

            //Job Mappings
            CreateMap<CreateJobDto, Job>();
            CreateMap<UpdateJobDto, Job>();
            CreateMap<Job, JobDto>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.JobStatusMappings.FirstOrDefault().MasterCode.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.JobStatusMappings.FirstOrDefault().MasterCode.DisplayName));
            CreateMap<Job, JobListDto>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.JobStatusMappings.FirstOrDefault().MasterCode.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.JobStatusMappings.FirstOrDefault().MasterCode.DisplayName));
            CreateMap<JobFilterDto, Job>();

            //Applicant Mapping
            CreateMap<CreateApplicantDto, Applicant>()
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DOB)));
            CreateMap<UpdateApplicantDto, Applicant>()
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DOB)));
            CreateMap<Applicant, ApplicantDto>()
                .ForMember(dest => dest.Identification, opt => opt.MapFrom(src => src.IdentificationCode.DisplayName))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.CityCode.DisplayName))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.StateCode.DisplayName))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.CountryCode.DisplayName));
            CreateMap<Applicant, ApplicantListDto>()
                .ForMember(dest => dest.IsLinkedToJob, opt => opt.MapFrom(src => src.ApplicantJobMappings.Any()))
                .ForMember(dest => dest.Identification, opt => opt.MapFrom(src => src.IdentificationCode.DisplayName))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.CityCode.DisplayName))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.StateCode.DisplayName))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.CountryCode.DisplayName));

            CreateMap<LinkApplicantDto, ApplicantJobMapping>();
            CreateMap<ChangeApplicantStatusDto, ApplicantJobMapping>();
            CreateMap<ApplicantJobMapping, TrackApplicantDto>()
                .ForMember(dest => dest.ApplicantId, opt => opt.MapFrom(src => src.ApplicantId))
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"))
                .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.Job.JobCode))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.MasterCode.DisplayName));
            CreateMap<Applicant, GetAllApplicantDto>()
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.FirstName} {src.MiddleName} {src.LastName}"));
            CreateMap<CreateEducationDto, Education>();
            CreateMap<UpdateEducationDto, Education>();
            CreateMap<Education, EducationListDto>()
                .ForMember(dest => dest.EducationCodeId, opt => opt.MapFrom(src => src.ApplicantEducationMappings.FirstOrDefault().EducationCode.Id))
                .ForMember(dest => dest.EducationType, opt => opt.MapFrom(src => src.ApplicantEducationMappings.FirstOrDefault().EducationCode.DisplayName));
            CreateMap<Education, EducationDto>()
                .ForMember(dest => dest.EducationCodeId, opt => opt.MapFrom(src => src.ApplicantEducationMappings.FirstOrDefault().EducationCode.Id))
                .ForMember(dest => dest.EducationType, opt => opt.MapFrom(src => src.ApplicantEducationMappings.FirstOrDefault().EducationCode.DisplayName));
            CreateMap<FileResponseDto, Resume>().ReverseMap();
            CreateMap<FileResponseDto, CoverLetter>().ReverseMap();
            CreateMap<ApplicantJobMapping, JobApplicantLinkDto>()
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"));

            //Applicant Evaluation Mapping
            CreateMap<AssignHiringManagerDto, ApplicantEvaluation>();
            CreateMap<ApplicantEvaluation, ApplicantEvaluationDto>()
                .ForMember(dest => dest.HiringManagerName, opt => opt.MapFrom(src => $"{src.HiringManager.FirstName} {src.HiringManager.LastName}"))
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"))
                .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.Job.JobCode))
                .ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.StatusCode.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.StatusCode.DisplayName));
            CreateMap<UpdateApplicantEvaluationDto, ApplicantEvaluation>();
            CreateMap<ChangeApplicantEvaluationStatusDto, ApplicantEvaluation>();
            CreateMap<ApplicantEvaluation, EvaluatedApplicantDto>()
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"));

            //Interview Schedule
            CreateMap<CreateInterviewScheduleDto, InterviewSchedule>();
            CreateMap<InterviewSchedule, InterviewScheduleDto>()
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"))
                .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.Job.JobCode));
            CreateMap<InterviewSchedule, InterviewListDto>()
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"))
                .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.Job.JobCode));

            //Interview Round
            CreateMap<CreateInterviewScheduleDto, InterviewRound>()
                .ForMember(dest => dest.InterviewerId, opt => opt.MapFrom(src => src.InterviewerId))
                .ForMember(dest => dest.InterviewStart, opt => opt.MapFrom(src => src.InterviewStart))
                .ForMember(dest => dest.InterviewEnd, opt => opt.MapFrom(src => src.InterviewEnd))
                .ForMember(dest => dest.InterviewDetails, opt => opt.MapFrom(src => src.InterviewDetails));
            CreateMap<AddRoundFeedbackDto, InterviewRound>();
            CreateMap<UpdateInterviewRoundDto, InterviewRound>();
            CreateMap<InterviewRound, InterviewRoundDto>()
                .ForMember(dest => dest.InterviewerName, opt => opt.MapFrom(src => $"{src.Interviewer.FirstName} {src.Interviewer.LastName}"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.StatusCode.DisplayName))
                .ForMember(dest => dest.InterviewStartDateFormatted, 
                    opt => opt.MapFrom(src => src.InterviewStart.Value.ToString("dd-MMM-yyyy HH:mm")))
                .ForMember(dest => dest.InterviewEndDateFormatted,
                    opt => opt.MapFrom(src => src.InterviewEnd.Value.ToString("dd-MMM-yyyy HH:mm")));

        }

        private string? ExtractPrefix(string name)
        {
            return name?.Contains('.') == true ? name.Split('.')[0] : name;
        }
    }
}