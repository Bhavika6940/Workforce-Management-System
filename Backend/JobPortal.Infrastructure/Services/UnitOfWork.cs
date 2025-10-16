#region using directives
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Application.Interfaces.Educations;
using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.Menus;
using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.Roles;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
#endregion

namespace JobPortal.Infrastructure.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _dbContext;
        private IDbContextTransaction? _transaction;

        public IMasterCodeRepository MasterCodes { get; private set; }
        public IAuthRepository Auths { get; private set; }
        public IUserRepository Users { get; private set; }
        public IRoleRepository Roles { get; private set;  }
        public IPermissionRepository Permissions { get; private set; }
        public IJobRepository Jobs { get; private set; }
        public IApplicantRepository Applicants { get; private set; }
        public IEducationRepository Educations { get; private set; }
        public IResumeRepository Resumes { get; private set; }
        public IApplicantEvaluationRepository ApplicantEvaluations { get; private set; }
        public IInterviewScheduleRepository InterviewSchedules { get; private set; }
        public IInterviewRoundRepository InterviewRounds { get; private set; }
        public IReportRepository Reports { get; private set; }
        public ICoverLetterRepository CoverLetters { get; private set; }
        public IRefreshTokenRepository RefreshTokens { get; private set; }
        public IPasswordResetTokenRepository PasswordResetTokens { get; private set; }
        public IMenuRepository Menus { get; private set; }

        public UnitOfWork(AppDBContext dbContext, IMasterCodeRepository masterCodes, 
            IAuthRepository auths, IUserRepository userRepository, IRoleRepository roleRepository, IJobRepository jobRepository, 
            IApplicantRepository applicantRepository, IEducationRepository educationRepository, IResumeRepository resumeRepository, ICoverLetterRepository coverLetterRepository,
            IApplicantEvaluationRepository applicantEvaluationRepository, IInterviewScheduleRepository interviewScheduleRepository,
            IInterviewRoundRepository interviewRoundRepository, IReportRepository reportRepository,
            IRefreshTokenRepository refreshTokenRepository,IPasswordResetTokenRepository passwordResetTokenRepository, 
            IMenuRepository menuRepository, IPermissionRepository permissionRepository) 
        {
            _dbContext = dbContext;
            MasterCodes = masterCodes;
            Auths = auths;
            Users = userRepository;
            Roles = roleRepository;
            Permissions = permissionRepository;
            Jobs = jobRepository;
            Applicants = applicantRepository;
            Educations = educationRepository;
            Resumes = resumeRepository;
            CoverLetters = coverLetterRepository;
            ApplicantEvaluations = applicantEvaluationRepository;
            InterviewSchedules = interviewScheduleRepository;
            InterviewRounds = interviewRoundRepository;
            Reports = reportRepository;
            RefreshTokens = refreshTokenRepository;
            PasswordResetTokens = passwordResetTokenRepository;
            Menus = menuRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if(_transaction != null )
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _dbContext.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            if(_transaction != null)
            {
                await _transaction.DisposeAsync();
            }

            await _dbContext.DisposeAsync();
        }
    }
}
