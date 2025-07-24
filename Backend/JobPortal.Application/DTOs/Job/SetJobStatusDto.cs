namespace JobPortal.Application.DTOs
{
    public class SetJobStatusDto
    {
        public int Id { get; set; }
        public int StatusId { get; set; }
        public string StatusCodeType { get; set; }
    }
}
