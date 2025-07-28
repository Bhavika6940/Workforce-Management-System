using JobPortal.Domain.Entities.Shared;

namespace JobPortal.Domain.Entities.Job
{
    public class JobStatusMapping
    {
        public int Id { get; set; }
        
        public int JobId { get; set; }
        public Job Job { get; set; } = new Job();
        
        public int MasterCodeId { get; set; }
        public MasterCode MasterCode { get; set; } = new MasterCode();

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;
    }
}