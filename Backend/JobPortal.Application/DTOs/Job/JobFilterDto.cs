namespace JobPortal.Application.DTOs.Job
{
    public class JobFilterDto
    {
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "title";
        public string? SortDirection { get; set; } = "asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
