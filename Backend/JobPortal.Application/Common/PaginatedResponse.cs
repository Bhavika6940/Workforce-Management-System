using JobPortal.Application.DTOs.InterviewSchedule;

namespace JobPortal.Application.Common
{
    public class PaginatedResponse<T>
    {
        private List<InterviewListDto> interviewListDtos;

        public List<T> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public PaginatedResponse(List<T> data, int totalCount, int pageNumber, int pageSize)
        {
            Data = data;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public PaginatedResponse(List<InterviewListDto> interviewListDtos)
        {
            this.interviewListDtos = interviewListDtos;
        }
    }
}
