using JobPortal.Domain.Entities.MasterCodes;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{
    public static class MasterCodeSeeder
    {
        public static void SeedMasterCodes(ModelBuilder modelBuilder)
        {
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
                new MasterCode { Id = 114, CodeType = "InterviewRound", CodeName = "FeedbackSubmitted", DisplayName = "Feedback Submitted", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
                new MasterCode { Id = 115, CodeType = "InterviewRound", CodeName = "Cancelled", DisplayName = "Cancelled", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
                new MasterCode { Id = 116, CodeType = "InterviewRound", CodeName = "Rescheduled", DisplayName = "Rescheduled", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 50 },
                new MasterCode { Id = 117, CodeType = "InterviewRound", CodeName = "NoShow", DisplayName = "No Show", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 60 }
            );
        }
    }
}
