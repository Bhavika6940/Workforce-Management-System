using JobPortal.Domain.Entities.Roles;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Configurations.Seeder
{
    public static class PermissionSeeder
    {
        public static void SeedPermissions(ModelBuilder modelBuilder)
        {
            //User Permission 
            modelBuilder.Entity<Permission>().HasData(
                 new Permission { Id = 1, Name = "User.GetAllUsers", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 2, Name = "User.GetByUserId", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 3, Name = "User.AddUser", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 4, Name = "User.UpdateUser", DisplayName = "Edit", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 5, Name = "User.DeleteUser", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Job Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 6, Name = "Job.GetAllFilterJobOpening", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 7, Name = "Job.GetJobById", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 8, Name = "Job.AddJobs", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 9, Name = "Job.UpdateJobs", DisplayName = "Edit", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 10, Name = "Job.DeleteJobs", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 11, Name = "Job.SetJobStatus", DisplayName = "SetStatus", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Applicant Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 12, Name = "Applicant.GetAllApplicants", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 13, Name = "Applicant.GetApplicantById", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 14, Name = "Applicant.TrackApplicantProgress", DisplayName = "Track", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 15, Name = "Applicant.LinkApplicant", DisplayName = "Link", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 16, Name = "Applicant.AddApplicant", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 17, Name = "Applicant.UpdateApplicant", DisplayName = "Edit", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 18, Name = "Applicant.DeleteApplicant", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );


            //Resume and CoverLetter Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 19, Name = "Resume.UploadResume", DisplayName = "Upload", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 20, Name = "Resume.ViewResume", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 21, Name = "Resume.DownloadResume", DisplayName = "Download", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 22, Name = "CoverLetter.UploadCoverLetter", DisplayName = "Upload", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 23, Name = "CoverLetter.ViewCoverLetter", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 24, Name = "CoverLetter.DownloadCoverLetter", DisplayName = "Download", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );


            //Interview Schedule Permission 
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 25, Name = "InterviewSchedule.GetAllInterviewSchedule", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 26, Name = "InterviewSchedule.GetInterviewSchedules", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 27, Name = "InterviewSchedule.AddRoundFeebackandRating", DisplayName = "Feedback", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 28, Name = "InterviewSchedule.ScheduleInterview", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 29, Name = "InterviewSchedule.UpdateInterviewRound", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 30, Name = "InterviewSchedule.DeleteInterviewRound", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Report Permission
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 31, Name = "Report.GetOpenPositionsReport", DisplayName = "ViewOpenPosition", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //MasterCode Permission
            modelBuilder.Entity<Permission>().HasData(
                  new Permission { Id = 32, Name = "MasterCode.GetMasterCodes", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 33, Name = "MasterCode.AddMasterCode", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 34, Name = "MasterCode.UpdateMasterCode", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                  new Permission { Id = 35, Name = "MasterCode.DeleteMasterCode", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Role Permission
            modelBuilder.Entity<Permission>().HasData(
                 new Permission { Id = 36, Name = "Role.GetAllRolesWithPermissions", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 37, Name = "Role.GetByRoleIdWithPermissions", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 38, Name = "Role.AddRoleWithPermission", DisplayName = "Create", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 39, Name = "Role.UpdateRoleAndPermission", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 40, Name = "Role.DeleteRoleAndPermission", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

            //Applicant evaluations Permission
            modelBuilder.Entity<Permission>().HasData(
                 new Permission { Id = 41, Name = "ApplicantEvaluation.GetAllApplicantEvaluation", DisplayName = "ViewAll", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 42, Name = "ApplicantEvaluation.GetApplicantEvaluation", DisplayName = "View", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 43, Name = "ApplicantEvaluation.AssignHiringManager", DisplayName = "Assign", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 44, Name = "ApplicantEvaluation.UpdateApplicantEvaluation", DisplayName = "Update", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true },
                 new Permission { Id = 45, Name = "ApplicantEvaluation.DeleteApplicantEvaluation", DisplayName = "Delete", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true }
            );

        }
    }
}
