using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.Interfaces.Applicant;

namespace JobPortal.Application.Services
{
    public class ApplicantService : IApplicantService
    {

        public Task<IEnumerable<ApplicantListDto>> GetAllApplicantsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ApplicantDto> GetApplicantByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task LinkApplicantAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TrackApplicantDto> TrackApplicantProgressAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task AddApplicantAsync(CreateApplicantDto createApplicantDto)
        {
            throw new NotImplementedException();
        }

        public Task UpdateApplicantAsync(UpdateApplicantDto updateApplicantDto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteApplicantAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
