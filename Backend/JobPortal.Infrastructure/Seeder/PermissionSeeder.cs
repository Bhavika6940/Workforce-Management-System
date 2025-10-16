using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{
    public static class PermissionSeeder
    {
        public static List<Permission> Permissions => new()
        {
            //USERS
            new Permission { Id = 1, Name = "USER_VIEWALL", DisplayName = "USER - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 2, Name = "USER_VIEW", DisplayName = "USER - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 3, Name = "USER_CREATE", DisplayName = "USER - CREATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 4, Name = "USER_EDIT", DisplayName = "USER - EDIT", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 5, Name = "USER_DELETE", DisplayName = "USER - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //JOBS
            new Permission { Id = 6, Name = "JOB_VIEWALL", DisplayName = "JOB - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 7, Name = "JOB_VIEW", DisplayName = "JOB - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 8, Name = "JOB_CREATE", DisplayName = "JOB - CREATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 9, Name = "JOB_EDIT", DisplayName = "JOB - EDIT", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 10, Name = "JOB_DELETE", DisplayName = "JOB - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 11, Name = "JOB_SETSTATUS", DisplayName = "JOB - SETSTATUS", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //APPLICANTS
            new Permission { Id = 12, Name = "APPLICANT_VIEWALL", DisplayName = "APPLICANT - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 13, Name = "APPLICANT_VIEW", DisplayName = "APPLICANT - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 14, Name = "APPLICANT_TRACK", DisplayName = "APPLICANT - TRACK", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 15, Name = "APPLICANT_LINK", DisplayName = "APPLICANT - LINK", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 16, Name = "APPLICANT_CREATE", DisplayName = "APPLICANT - CREATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 17, Name = "APPLICANT_EDIT", DisplayName = "APPLICANT - EDIT", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 18, Name = "APPLICANT_DELETE", DisplayName = "APPLICANT - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //RESUMES
            new Permission { Id = 19, Name = "RESUME_UPLOAD", DisplayName = "RESUME - UPLOAD", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 20, Name = "RESUME_VIEW", DisplayName = "RESUME - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 21, Name = "RESUME_DOWNLOAD", DisplayName = "RESUME - DOWNLOAD", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //COVER LETTERS
            new Permission { Id = 22, Name = "COVERLETTER_UPLOAD", DisplayName = "COVERLETTER - UPLOAD", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 23, Name = "COVERLETTER_VIEW", DisplayName = "COVERLETTER - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 24, Name = "COVERLETTER_DOWNLOAD", DisplayName = "COVERLETTER - DOWNLOAD", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //INTERVIEW SCHEDULES
            new Permission { Id = 25, Name = "INTERVIEWSCHEDULE_VIEWALL", DisplayName = "INTERVIEWSCHEDULE - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 26, Name = "INTERVIEWSCHEDULE_VIEW", DisplayName = "INTERVIEWSCHEDULE - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 27, Name = "INTERVIEWSCHEDULE_FEEDBACK", DisplayName = "INTERVIEWSCHEDULE  - FEEDBACK", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 28, Name = "INTERVIEWSCHEDULE_CREATE", DisplayName = "INTERVIEWSCHEDULE - CREATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 29, Name = "INTERVIEWSCHEDULE_UPDATE", DisplayName = "INTERVIEWSCHEDULE - UPDATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 30, Name = "INTERVIEWSCHEDULE_DELETE", DisplayName = "INTERVIEWSCHEDULE - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            //REPORTS
            new Permission { Id = 31, Name = "REPORT_VIEWOPENPOSITION", DisplayName = "REPORT - VIEWOPENPOSITION", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //MASTER CODES
            new Permission { Id = 32, Name = "MASTERCODE_VIEWALL", DisplayName = "MASTERCODE - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 33, Name = "MASTERCODE_CREATE", DisplayName = "MASTERCODE - CREATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 34, Name = "MASTERCODE_UPDATE", DisplayName = "MASTERCODE - UPDATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 35, Name = "MASTERCODE_DELETE", DisplayName = "MASTERCODE - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },

            //ROLES
            new Permission { Id = 36, Name = "ROLE_VIEWALL", DisplayName = "ROLE - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 37, Name = "ROLE_VIEW", DisplayName = "ROLE - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 38, Name = "ROLE_CREATE", DisplayName = "ROLE - CREATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 39, Name = "ROLE_UPDATE", DisplayName = "ROLE - UPDATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 40, Name = "ROLE_DELETE", DisplayName = "ROLE - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            
            //APPLICANT EVALUATIONS
            new Permission { Id = 41, Name = "APPLICANTEVALUATION_VIEWALL", DisplayName = "APPLICANTEVALUATION - VIEWALL", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 42, Name = "APPLICANTEVALUATION_VIEW", DisplayName = "APPLICANTEVALUATION - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 43, Name = "APPLICANTEVALUATION_ASSIGN", DisplayName = "APPLICANTEVALUATION - ASSIGN", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 44, Name = "APPLICANTEVALUATION_UPDATE", DisplayName = "APPLICANTEVALUATION - UPDATE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 45, Name = "APPLICANTEVALUATION_DELETE", DisplayName = "APPLICANTEVALUATION - DELETE", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },

            //OTHERS
            new Permission { Id = 46, Name = "MASTERCODE_VIEW", DisplayName = "MASTERCODE - VIEW", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 47, Name = "APPLICANTEVALUATION_CHANGE_STATUS", DisplayName = "APPLICANTEVALUATION - CHANGE STATUS", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
            new Permission { Id = 48, Name = "APPLICANT_CHANGE_STATUS", DisplayName = "APPLICANT - CHANGE STATUS", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
        };

        public static void SeedPermissions(ModelBuilder modelBuilder)
        {
            //Permission list
            modelBuilder.Entity<Permission>().HasData(Permissions);
        }
    }
}