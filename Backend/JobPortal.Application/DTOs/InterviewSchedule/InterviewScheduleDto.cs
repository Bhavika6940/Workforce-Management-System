using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class InterviewScheduleDto
    {
        public int Id { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string JobCode {  get; set; } = string.Empty;
  
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; } = DateTime.Now;

        public List<InterviewRoundDto> InterviewRounds { get; set; }
    }
}
