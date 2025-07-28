namespace JobPortal.Application.DTOs.User
{
    public class UserFiltersDto
    {
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "firstname";
        public string? SortDirection { get; set; } = "asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }
}
