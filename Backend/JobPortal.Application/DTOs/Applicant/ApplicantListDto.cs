namespace JobPortal.Application.DTOs.Applicant
{
    public class ApplicantListDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AlternatePhone { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
        public string Pan { get; set; } = string.Empty;
        public int IdentificationId { get; set; }
        public string Identification { get; set; } = string.Empty;
        public string IdentificationNumber { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string City { get; set; } = string.Empty;
        public string? OtherCity { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public int StateId { get; set; }
        public string State { get; set; } = string.Empty;
        public string? OtherState { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public string Country { get; set; } = string.Empty;
        public string? OtherCountry { get; set; } = string.Empty;
        public string TechnologyStack { get; set; } = string.Empty;
        public decimal TotalExperience{ get; set; } = 0.0m;
        public bool IsLinkedToJob { get; set; } = false;
        public bool IsActive { get; set; } = false;
    }
}
