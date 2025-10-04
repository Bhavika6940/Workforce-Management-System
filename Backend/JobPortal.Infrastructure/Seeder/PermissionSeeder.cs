using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{
    public static class PermissionSeeder
    {
        public static void SeedPermissions(ModelBuilder modelBuilder)
        {
            //User Permission 
            modelBuilder.Entity<Permission>().HasData(
                 new Permission { Id = 1, Name = "USER_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 2, Name = "USER_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 3, Name = "USER_CREATE", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 4, Name = "USER_EDIT", DisplayName = "Edit", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 5, Name = "USER_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Job Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 6, Name = "JOB_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 7, Name = "JOB_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 8, Name = "JOB_CREATE", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 9, Name = "JOB_EDIT", DisplayName = "Edit", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 10, Name = "JOB_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 11, Name = "JOB_SETSTATUS", DisplayName = "SetStatus", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Applicant Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 12, Name = "APPLICANT_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 13, Name = "APPLICANT_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 14, Name = "APPLICANT_TRACK", DisplayName = "Track", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 15, Name = "APPLICANT_LINK", DisplayName = "Link", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 16, Name = "APPLICANT_CREATE", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 17, Name = "APPLICANT_EDIT", DisplayName = "Edit", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 18, Name = "APPLICANT_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );


            //Resume and CoverLetter Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 19, Name = "RESUME_UPLOAD", DisplayName = "Upload", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 20, Name = "RESUME_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 21, Name = "RESUME_DOWNLOAD", DisplayName = "Download", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 22, Name = "COVERLETTER_UPLOAD", DisplayName = "Upload", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 23, Name = "COVERLETTER_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 24, Name = "COVERLETTER_DOWNLOAD", DisplayName = "Download", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );


            //Interview Schedule Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 25, Name = "INTERVIEWSCHEDULE_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 26, Name = "INTERVIEWSCHEDULE_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 27, Name = "INTERVIEWSCHEDULE_FEEDBACK", DisplayName = "Feedback", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 28, Name = "INTERVIEWSCHEDULE_CREATE", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 29, Name = "INTERVIEWSCHEDULE_UPDATE", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 30, Name = "INTERVIEWSCHEDULE_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Report Permission
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 31, Name = "REPORT_VIEWOPENPOSITION", DisplayName = "ViewOpenPosition", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //MasterCode Permission
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 32, Name = "MASTERCODE_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 33, Name = "MASTERCODE_CREATE", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 34, Name = "MASTERCODE_UPDATE", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 35, Name = "MASTERCODE_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },

                  new Permission { Id = 46, Name = "MASTERCODE_VIEW", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Role Permission
            modelBuilder.Entity<Permission>().HasData(
                 new Permission { Id = 36, Name = "ROLE_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 37, Name = "ROLE_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 38, Name = "ROLE_CREATE", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 39, Name = "ROLE_UPDATE", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 40, Name = "ROLE_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Applicant evaluations Permission
            modelBuilder.Entity<Permission>().HasData(
                 new Permission { Id = 41, Name = "APPLICANTEVALUATION_VIEWALL", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 42, Name = "APPLICANTEVALUATION_VIEW", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 43, Name = "APPLICANTEVALUATION_ASSIGN", DisplayName = "Assign", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 44, Name = "APPLICANTEVALUATION_UPDATE", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 45, Name = "APPLICANTEVALUATION_DELETE", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

        }
    }
}
