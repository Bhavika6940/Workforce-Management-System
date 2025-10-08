using JobPortal.Application.DTOs.Dashboard;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Domain.Constants;

namespace JobPortal.Application.Providers
{
    public class InterviewerDashboardProvider : IDashboardProvider
    {
        public string Role => RoleConstant.Interviewer;
        private readonly IInterviewerDashboardRepository _interviewerDashboardRepository;

        public InterviewerDashboardProvider(IInterviewerDashboardRepository interviewerDashboardRepository)
        {
            _interviewerDashboardRepository = interviewerDashboardRepository;
        }

        public async Task<List<DashboardModuleDto>> GetModulesAsync(int userId)
        {
            var upcomingInterviews = await _interviewerDashboardRepository.GetUpcomingInterviewsAsync(userId);

            return new List<DashboardModuleDto> 
            {
                new DashboardModuleDto 
                { 
                    Name = nameof(DashboardConstant.UpcomingInterviews), 
                    DisplayName = DashboardConstant.UpcomingInterviews, 
                    Data = new { UpcomingInterviews =  upcomingInterviews } 
                }
            };
        }
    }
}
