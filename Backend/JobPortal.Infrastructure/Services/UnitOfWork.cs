using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Infrastructure.Data;

namespace JobPortal.Infrastructure.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _dbContext;

        public IMasterCodeRepository MasterCodes { get; private set; }
        public IAuthRepository Auths { get; private set; }
        public IUserRepository Users { get; private set; }
        public IJobRepository Jobs { get; private set; }
        public IApplicantRepository Applicants { get; private set; }
        
        public UnitOfWork(AppDBContext dbContext, IMasterCodeRepository masterCodes, IAuthRepository auths, 
            IUserRepository userRepository, IJobRepository jobRepository, IApplicantRepository applicantRepository) 
        {
            _dbContext = dbContext;
            MasterCodes = masterCodes;
            Auths = auths;
            Users = userRepository;
            Jobs = jobRepository;
            Applicants = applicantRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
