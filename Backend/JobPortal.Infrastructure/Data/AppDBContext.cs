using JobPortal.Domain.Entities.ApplicantEvaluations;
using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Interview;
using JobPortal.Domain.Entities.Interviews;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.MasterCodes;
using JobPortal.Domain.Entities.RefreshToken;
using JobPortal.Domain.Entities.Roles;
using JobPortal.Domain.Entities.Users;
using JobPortal.Infrastructure.Configurations;
using JobPortal.Infrastructure.Configurations.Seeder;
using Microsoft.EntityFrameworkCore;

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
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<CoverLetter> CoverLetters { get; set; }
        public DbSet<ApplicantResumeMapping> ApplicantResumeMappings { get; set; }
        public DbSet<ApplicantCoverLetterMapping> ApplicantCoverLetterMappings { get; set; }
        public DbSet<ApplicantJobMapping> ApplicantJobMappings { get; set; }
        public DbSet<ApplicantEvaluation> ApplicantEvaluations { get; set; }
        public DbSet<InterviewSchedule> InterviewSchedules { get; set; }
        public DbSet<InterviewRound> InterviewRounds { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new JobEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RoleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new MasterCodeEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ResumeEntityConfiguration());
            modelBuilder.ApplyConfiguration(new CoverLetterEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantEvaluationEntityConfiguration());
            modelBuilder.ApplyConfiguration(new InterviewScheduleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new InterviewRoundEntityConfiguration());

            //Soft Delete
            modelBuilder.Entity<MasterCode>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Role>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Permission>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<RolePermissionMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<RefreshToken>().HasQueryFilter(u => !u.User.IsDeleted);
            modelBuilder.Entity<UserRoleMapping>().HasQueryFilter(urm => !urm.IsDeleted);
            modelBuilder.Entity<Job>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<JobStatusMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Applicant>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Resume>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<CoverLetter>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantResumeMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantCoverLetterMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantJobMapping>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApplicantEvaluation>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<InterviewSchedule>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<InterviewRound>().HasQueryFilter(u => !u.IsDeleted);

            //Seeding Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin", DisplayName = "Admin", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                new Role { Id = 2, Name = "HRManager", DisplayName = "HR Manager", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                new Role { Id = 3, Name = "HiringManager", DisplayName = "Hiring Manager", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                new Role { Id = 4, Name = "Interviewer", DisplayName = "Interviewer", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            PermissionSeeder.SeedPermissions(modelBuilder);
            RolePermissionSeeder.SeedRolePermissionMappings(modelBuilder);

            //Role Permission Mapping
            modelBuilder.Entity<RolePermissionMapping>()
                .HasKey(rpm => rpm.Id);

            modelBuilder.Entity<RolePermissionMapping>()
                .HasIndex(rpm => new { rpm.RoleId, rpm.PermissionId })
                .IsUnique();

            modelBuilder.Entity<RolePermissionMapping>()
                .HasOne(rpm => rpm.Role)
                .WithMany(r => r.RolePermissionMapping)
                .HasForeignKey(rpm => rpm.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermissionMapping>()
                .HasOne(rpm => rpm.Permission)
                .WithMany(r => r.RolePermissionMapping)
                .HasForeignKey(rpm => rpm.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            //Seeding Admin User & UserRoleMapping 
            modelBuilder.Entity<User>().HasData(
                new User {
                    Id = 1,
                    Username = "admin",
                    FirstName = "FNadmin",
                    LastName = "LNadmin",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Email = "admin@jobportal.com",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    ModifiedBy = 1,
                    ModifiedOn = DateTime.Now,
                    IsActive = true
                });

            modelBuilder.Entity<UserRoleMapping>().HasData(
                new UserRoleMapping {
                    Id = 1,
                    RoleId = 1,
                    UserId = 1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    ModifiedBy = 1,
                    ModifiedOn = DateTime.Now
                });

            modelBuilder.Entity<UserRoleMapping>()
                 .HasKey(urm => new { urm.Id });

            modelBuilder.Entity<UserRoleMapping>()
                .HasIndex(urm => new { urm.UserId, urm.RoleId })
                .IsUnique();

            modelBuilder.Entity<UserRoleMapping>()
                .HasOne(urm => urm.User)
                .WithMany(u => u.UserRoleMapping)
                .HasForeignKey(urm => urm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRoleMapping>()
                .HasOne(urm => urm.Role)
                .WithMany(r => r.UserRoleMapping)
                .HasForeignKey(urm => urm.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            //Job
            modelBuilder.Entity<Job>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(j => j.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Job>(entity => {
                entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<JobStatusMapping>()
                .HasOne(jm => jm.Job)
                .WithMany(j => j.JobStatusMappings)
                .HasForeignKey(jm => jm.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<JobStatusMapping>()
                .HasOne(jm => jm.MasterCode)
                .WithMany()
                .HasForeignKey(jm => jm.MasterCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            //Applicant Resume
            modelBuilder.Entity<ApplicantResumeMapping>()
                .HasOne(arm => arm.Applicant)
                .WithMany(a => a.ApplicantResumeMappings)
                .HasForeignKey(arm => arm.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicantResumeMapping>()
                .HasOne(arm => arm.Resume)
                .WithMany(r => r.ApplicantResumeMappings)
                .HasForeignKey(arm => arm.ResumeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Applicant CoverLetter
            modelBuilder.Entity<ApplicantCoverLetterMapping>()
                .HasOne(arm => arm.Applicant)
                .WithMany(a => a.ApplicantCoverLetterMappings)
                .HasForeignKey(arm => arm.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicantCoverLetterMapping>()
                .HasOne(arm => arm.CoverLetter)
                .WithMany(r => r.ApplicantCoverLetterMappings)
                .HasForeignKey(arm => arm.CoverLetterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Applicant>(entity => {
                entity.Property(a => a.TotalExperience).HasColumnType("decimal(18,2)");
            });

            //Applicant Job
            modelBuilder.Entity<ApplicantJobMapping>()
                .HasKey(ajm => ajm.Id);

            modelBuilder.Entity<ApplicantJobMapping>()
                .HasIndex(jam => new { jam.ApplicantId, jam.JobId, jam.StatusCodeId })
                .IsUnique();

            modelBuilder.Entity<ApplicantJobMapping>()
                .HasOne(ajm => ajm.Applicant)
                .WithMany(a => a.ApplicantJobMappings)
                .HasForeignKey(ajm => ajm.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicantJobMapping>()
                .HasOne(ajm => ajm.Job)
                .WithMany(a => a.ApplicantJobMappings)
                .HasForeignKey(ajm => ajm.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicantJobMapping>()
                .HasOne(ajm => ajm.MasterCode)
                .WithMany()
                .HasForeignKey(ajm => ajm.StatusCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            //Applicant Evaluation
            modelBuilder.Entity<ApplicantEvaluation>()
                .HasKey(ape => ape.Id);

            modelBuilder.Entity<ApplicantEvaluation>()
                .HasIndex(ape => new { ape.ApplicantId, ape.JobId })
                .IsUnique();

            modelBuilder.Entity<ApplicantEvaluation>()
                .HasOne(ape => ape.Applicant)
                .WithMany(a => a.ApplicantEvaluations)
                .HasForeignKey(ape => ape.ApplicantId)
                .OnDelete(DeleteBehavior.Restrict);

            //Interview Schedule
            modelBuilder.Entity<InterviewSchedule>()
                .HasKey(isc => isc.Id);

            modelBuilder.Entity<InterviewSchedule>()
                .HasOne(isc => isc.Job)
                .WithMany(j => j.InterviewSchedules)
                .HasForeignKey(isc => isc.JobId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InterviewSchedule>()
                .HasOne(isc => isc.Job)
                .WithMany(j => j.InterviewSchedules)
                .HasForeignKey(isc => isc.JobId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InterviewSchedule>()
               .HasOne(isc => isc.Applicant)
               .WithMany(a => a.InterviewSchedules)
               .HasForeignKey(isc => isc.ApplicantId)
               .OnDelete(DeleteBehavior.Restrict);

            //Interview Round
            modelBuilder.Entity<InterviewRound>()
                .HasKey(ird => ird.Id);

            modelBuilder.Entity<InterviewRound>()
                .HasOne(ird => ird.InterviewSchedule)
                .WithMany(sch => sch.InterviewRounds)
                .HasForeignKey(ird => ird.InterviewScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            //Seeding data for MasterCodes
            //For JobStatus
            modelBuilder.Entity<MasterCode>().HasData(
                new MasterCode { Id = 101, CodeType = "JobStatus", CodeName = "Open", DisplayName = "Open", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
                new MasterCode { Id = 102, CodeType = "JobStatus", CodeName = "Closed", DisplayName = "Closed", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
                new MasterCode { Id = 103, CodeType = "JobStatus", CodeName = "OnHold", DisplayName = "OnHold", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 }
            );

            //For ApplicationStatus
            modelBuilder.Entity<MasterCode>().HasData(
                new MasterCode { Id = 104, CodeType = "ApplicationStatus", CodeName = "Applied", DisplayName = "Applied", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
                new MasterCode { Id = 105, CodeType = "ApplicationStatus", CodeName = "Interviewing", DisplayName = "Interviewing", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
                new MasterCode { Id = 106, CodeType = "ApplicationStatus", CodeName = "Selected", DisplayName = "Selected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
                new MasterCode { Id = 107, CodeType = "ApplicationStatus", CodeName = "Rejected", DisplayName = "Rejected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
                new MasterCode { Id = 108, CodeType = "ApplicationStatus", CodeName = "OfferSent", DisplayName = "Offer Sent", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 50 }
            );

            //For InterviewDecision
            modelBuilder.Entity<MasterCode>().HasData(
                new MasterCode { Id = 109, CodeType = "ApplicantEvaluation", CodeName = "Pending", DisplayName = "Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
                new MasterCode { Id = 110, CodeType = "ApplicantEvaluation", CodeName = "Selected", DisplayName = "Selected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
                new MasterCode { Id = 111, CodeType = "ApplicantEvaluation", CodeName = "Rejected", DisplayName = "Rejected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 }
            );

            //For InterviewRound
            modelBuilder.Entity<MasterCode>().HasData(
                new MasterCode { Id = 112, CodeType = "InterviewRound", CodeName = "Pending", DisplayName = "Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
                new MasterCode { Id = 113, CodeType = "InterviewRound", CodeName = "Completed", DisplayName = "Completed", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
                new MasterCode { Id = 114, CodeType = "InterviewRound", CodeName = "FeedbackSumbitted", DisplayName = "Feedback Submitted", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
                new MasterCode { Id = 115, CodeType = "InterviewRound", CodeName = "Cancelled", DisplayName = "Cancelled", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
                new MasterCode { Id = 116, CodeType = "InterviewRound", CodeName = "Rescheduled", DisplayName = "Rescheduled", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 50 },
                new MasterCode { Id = 117, CodeType = "InterviewRound", CodeName = "NoShow", DisplayName = "No Show", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 60 }
            );
    
        }
    }
}