using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.Menus;
using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Application.Interfaces.Educations;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.Roles;
using JobPortal.Application.Interfaces.Users;

namespace JobPortal.Application.Interfaces.Shared
{
    public interface IUnitOfWork : IDisposable
    {
        IMasterCodeRepository MasterCodes { get; }
        IAuthRepository Auths { get; }
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        IPermissionRepository Permissions { get; } 
        IJobRepository Jobs { get; }
        IApplicantRepository Applicants { get; }
        IEducationRepository Educations { get; }
        IResumeRepository Resumes { get; }
        IApplicantEvaluationRepository ApplicantEvaluations { get;  }
        IInterviewScheduleRepository InterviewSchedules { get; }
        IInterviewRoundRepository InterviewRounds { get; }
        IReportRepository Reports { get; }
        ICoverLetterRepository CoverLetters { get;  }
        IRefreshTokenRepository RefreshTokens { get;}
        IPasswordResetTokenRepository PasswordResetTokens { get; }
        IMenuRepository Menus { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
