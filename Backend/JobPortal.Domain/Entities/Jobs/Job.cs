using JobPortal.Domain.Entities.Applicants;
using JobPortal.Domain.Entities.Interview;

namespace JobPortal.Domain.Entities.Jobs
{
    public class Job
    {
        public int Id { get; set; }
        public string JobCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public decimal Salary { get; set; } = 0.00m;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public ICollection<JobStatusMapping> JobStatusMappings { get; set; }
        public ICollection<ApplicantJobMapping> ApplicantJobMappings { get; set; }
        public ICollection<InterviewSchedule> InterviewSchedules { get; set; }

    }
}
