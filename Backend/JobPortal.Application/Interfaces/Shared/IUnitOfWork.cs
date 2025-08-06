using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Application.Interfaces.Users;

namespace JobPortal.Application.Interfaces.Shared
{
    public interface IUnitOfWork : IDisposable
    {
        IMasterCodeRepository MasterCodes { get; }
        IAuthRepository Auths { get; }
        IUserRepository Users { get; }
        IJobRepository Jobs { get; }
        IApplicantRepository Applicants { get; }
        IApplicantEvaluationRepository ApplicantEvaluations { get;  }
        IInterviewScheduleRepository InterviewSchedules { get; }
        IInterviewRoundRepository InterviewRounds { get; }
        IReportRepository Reports { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
