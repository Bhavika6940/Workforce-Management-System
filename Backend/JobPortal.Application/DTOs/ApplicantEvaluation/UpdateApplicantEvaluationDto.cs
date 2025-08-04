namespace JobPortal.Application.DTOs.ApplicantEvaluation
{
    public class UpdateApplicantEvaluationDto
    {
        public int Id { get; set; }
        public int HiringManagerId { get; set; }
        public int ApplicantId { get; set; }
        public int JobId { get; set; }
        public int StatusCodeId { get; set; }
    }
}
