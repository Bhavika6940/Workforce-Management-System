using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.MasterCodes;
using JobPortal.Domain.Entities.RefreshToken;
using JobPortal.Domain.Entities.Roles;
using JobPortal.Domain.Entities.Users;
using JobPortal.Domain.Entities.Menus;
using JobPortal.Infrastructure.Configurations.Applicants;
using JobPortal.Infrastructure.Configurations.ApplicantEvaluations;
using JobPortal.Infrastructure.Configurations.Interviews;
using JobPortal.Infrastructure.Configurations.Jobs;
using JobPortal.Infrastructure.Configurations.MasterCodes;
using JobPortal.Infrastructure.Configurations.Roles;
using JobPortal.Infrastructure.Configurations.Users;
using JobPortal.Infrastructure.Configurations.Menus;
using JobPortal.Infrastructure.Seeder;
using Microsoft.EntityFrameworkCore;
using JobPortal.Domain.Entities.Tokens;
using JobPortal.Infrastructure.Configurations.Educations;

namespace JobPortal.Infrastructure.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        #region All DBSets
        
        public DbSet<MasterCode> MasterCodes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermissionMapping> RolePermissionMappings { get; set; }
        public DbSet<UserRoleMapping> UserRoleMappings { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobStatusMapping> JobStatusMapping { get; set; }
        public DbSet<Applicant> Applicants { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<CoverLetter> CoverLetters { get; set; }
        public DbSet<ApplicantEducationMapping> ApplicantEducationMappings { get; set; }
        public DbSet<ApplicantResumeMapping> ApplicantResumeMappings { get; set; }
        public DbSet<ApplicantCoverLetterMapping> ApplicantCoverLetterMappings { get; set; }
        public DbSet<ApplicantJobMapping> ApplicantJobMappings { get; set; }
        public DbSet<ApplicantEvaluation> ApplicantEvaluations { get; set; }
        public DbSet<InterviewSchedule> InterviewSchedules { get; set; }
        public DbSet<InterviewRound> InterviewRounds { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<PasswordResetToken> PasswordResetToken {  get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<RoleMenuMapping> RoleMenuMappings { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Configure sequence for tables
            ConfigureSeqeunce<User>(modelBuilder, "UserSeq", 2);                                        //Starting the sequence 2 number form seeded data
            ConfigureSeqeunce<MasterCode>(modelBuilder, "MasterCodeSeq", 118);                          //Starting the sequence 118 number form seeded data
            ConfigureSeqeunce<Role>(modelBuilder, "RoleSeq", 5);                                        //Starting the sequence 5 number form seeded data
            ConfigureSeqeunce<Permission>(modelBuilder, "PermissionSeq", 46);                           //Starting the sequence 46 number form seeded data
            ConfigureSeqeunce<RolePermissionMapping>(modelBuilder, "RolePermissionMappingSeq", 49);     //Starting the sequence 49 number form seeded data
            ConfigureSeqeunce<UserRoleMapping>(modelBuilder, "UserRoleMappingSeq", 2);                  //Starting the sequence 2 number form seeded data
            ConfigureSeqeunce<Menu>(modelBuilder, "MenuSeq", 9);                                        //Starting the sequence 9 number form seeded data
            ConfigureSeqeunce<RoleMenuMapping>(modelBuilder, "RoleMenuMappingSeq", 16);                 //Starting the sequence 16 number form seeded data
            ConfigureSeqeunce<RefreshToken>(modelBuilder, "RefreshTokenSeq", 1);
            ConfigureSeqeunce<PasswordResetToken>(modelBuilder, "PasswordResetTokenSeq", 1);
            ConfigureSeqeunce<Job>(modelBuilder, "JobSeq", 1);
            ConfigureSeqeunce<JobStatusMapping>(modelBuilder, "JobStatusMappingSeq", 1);
            ConfigureSeqeunce<Applicant>(modelBuilder, "ApplicantSeq", 1);
            ConfigureSeqeunce<Education>(modelBuilder, "EducationSeq", 1);
            ConfigureSeqeunce<Resume>(modelBuilder, "ResumeSeq", 1);
            ConfigureSeqeunce<CoverLetter>(modelBuilder, "CoverLetterSeq", 1);
            ConfigureSeqeunce<ApplicantResumeMapping>(modelBuilder, "ApplicantResumeMappingSeq", 1);
            ConfigureSeqeunce<ApplicantCoverLetterMapping>(modelBuilder, "ApplicantCoverLetterMappingSeq", 1);
            ConfigureSeqeunce<ApplicantJobMapping>(modelBuilder, "ApplicantJobMappingSeq", 1);
            ConfigureSeqeunce<ApplicantEvaluation>(modelBuilder, "ApplicantEvaluationSeq", 1);
            ConfigureSeqeunce<InterviewSchedule>(modelBuilder, "InterviewScheduleSeq", 1);
            ConfigureSeqeunce<InterviewRound>(modelBuilder, "InterviewRoundSeq", 1);

            //Entity Configuration
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RoleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PermissionEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RolePermissionMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new MenuEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RoleMenuEntityConfiguration());
            modelBuilder.ApplyConfiguration(new MasterCodeEntityConfiguration());
            modelBuilder.ApplyConfiguration(new JobEntityConfiguration());
            modelBuilder.ApplyConfiguration(new JobStatusMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantEntityConfiguration());
            modelBuilder.ApplyConfiguration(new EducationEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ResumeEntityConfiguration());
            modelBuilder.ApplyConfiguration(new CoverLetterEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantJobMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantEducationMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantResumeMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantCoverLetterMappingEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantEvaluationEntityConfiguration());
            modelBuilder.ApplyConfiguration(new InterviewScheduleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new InterviewRoundEntityConfiguration());

            //Soft Delete
            modelBuilder.Entity<MasterCode>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Role>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Permission>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<RolePermissionMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<UserRoleMapping>().HasQueryFilter(urm => !urm.IsDeleted);
            modelBuilder.Entity<Menu>().HasQueryFilter(urm => !urm.IsDeleted);
            modelBuilder.Entity<RoleMenuMapping>().HasQueryFilter(urm => !urm.IsDeleted);
            modelBuilder.Entity<RefreshToken>().HasQueryFilter(u => !u.User.IsDeleted);
            modelBuilder.Entity<Job>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<JobStatusMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Applicant>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Education>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Resume>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<CoverLetter>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantEducationMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantResumeMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantCoverLetterMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantJobMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantEvaluation>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<InterviewSchedule>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<InterviewRound>().HasQueryFilter(u => !u.IsDeleted);

            //All Seeders
            UserSeeder.SeedUsers(modelBuilder);
            RolePermissionSeeder.SeedRolePermissionMappings(modelBuilder);
            PermissionSeeder.SeedPermissions(modelBuilder);
            MasterCodeSeeder.SeedMasterCodes(modelBuilder);
            MenuSeeder.SeedMenus(modelBuilder);
        }

        private void ConfigureSeqeunce<TEntity>(ModelBuilder modelBuilder, string sequenceName, int startNumber)
            where TEntity : class
        {
            //Create a dummy sequence so EF tracks it
            modelBuilder.HasSequence<int>(sequenceName, schema: "dbo")
                .StartsAt(startNumber)
                .IncrementsBy(1);

            //Default value for ID column
            modelBuilder.Entity<TEntity>()
                .Property<int>("Id")
                .HasDefaultValueSql($"NEXT VALUE FOR dbo.{sequenceName}");

        }

    }
}