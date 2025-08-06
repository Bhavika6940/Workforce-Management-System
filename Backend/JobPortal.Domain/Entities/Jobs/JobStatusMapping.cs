using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Domain.Entities.Jobs
{
    public class JobStatusMapping
    {
        public int Id { get; set; }
        
        public int JobId { get; set; }
        public Job Job { get; set; }
        
        public int MasterCodeId { get; set; }
        public MasterCode MasterCode { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}