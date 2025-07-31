using AutoMapper;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.DTOs.User;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile() {
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();
            CreateMap<User, UserDto>().ForMember(dest => dest.Roles,
             opt => opt.MapFrom(src => src.UserRoleMapping.Select(urm => new RoleDto { Id = urm.Role.Id, Name = urm.Role.Name}).ToList()));

            CreateMap<User, UserListDto>().ForMember(dest => dest.RoleNames,
             opt => opt.MapFrom(src => src.UserRoleMapping.Select(ur => ur.Role.Name).ToList()));

            CreateMap<CreateJobDto, Job>();
            CreateMap<UpdateJobDto, Job>();
            CreateMap<Job, JobDto>();
            CreateMap<Job, JobListDto>().ForMember(dest => dest.Status,
             opt => opt.MapFrom(src => src.JobStatusMappings.OrderByDescending(sm => sm.ModifiedOn).FirstOrDefault().MasterCode.DisplayName));
            CreateMap<JobFilterDto, Job>();

            CreateMap<CreateApplicantDto, Applicant>();
            CreateMap<UpdateApplicantDto, Applicant>();
            CreateMap<Applicant, ApplicantDto>();
            CreateMap<Applicant, ApplicantListDto>();
            CreateMap<LinkApplicantDto, ApplicantJobMapping>();
            CreateMap<ApplicantJobMapping, TrackApplicantDto>()
                .ForMember(dest => dest.ApplicantId, opt => opt.MapFrom(src => src.ApplicantId))
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => $"{src.Applicant.FirstName} {src.Applicant.MiddleName} {src.Applicant.LastName}"))
                .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.Job.JobCode))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.MasterCode.CodeName));
            CreateMap<FileResponseDto, Resume>().ReverseMap();
            CreateMap<FileResponseDto, CoverLetter>().ReverseMap();

        }
    }
}