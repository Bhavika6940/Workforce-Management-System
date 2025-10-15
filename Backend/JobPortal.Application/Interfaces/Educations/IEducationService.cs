using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Education;

namespace JobPortal.Application.Interfaces.Educations
{
    public interface IEducationService
    {
        Task<Result<List<EducationDto>>> GetByApplicantIdAsync(int applicantId);
        Task<Result<EducationDto>> GetByEducationIdAsync(int id);
        Task<Result<int>> AddEducationAsync(CreateEducationDto createEducationDto);
        Task<Result<int>> UpdateEducationAsync(UpdateEducationDto updateEducationDto);
        Task<Result<int>> DeleteEducationAsync(int userId);
    }
}
