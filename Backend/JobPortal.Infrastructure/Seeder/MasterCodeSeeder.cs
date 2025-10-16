using DocumentFormat.OpenXml.Presentation;
using JobPortal.Domain.Entities.MasterCodes;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Seeder
{

    public static class MasterCodeSeeder
    {
        public static List<MasterCode> MasterCodes => new()
        {
            //JobStatus
            new MasterCode { Id = 101, CodeType = "JobStatus", CodeName = "Open", DisplayName = "Open", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 102, CodeType = "JobStatus", CodeName = "Closed", DisplayName = "Closed", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 103, CodeType = "JobStatus", CodeName = "OnHold", DisplayName = "OnHold", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
            //ApplicationStatus
            new MasterCode { Id = 104, CodeType = "ApplicationStatus", CodeName = "Applied", DisplayName = "Applied", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 105, CodeType = "ApplicationStatus", CodeName = "Interviewing", DisplayName = "Interviewing", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 106, CodeType = "ApplicationStatus", CodeName = "Selected", DisplayName = "Shortlisted – Interview Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
            new MasterCode { Id = 107, CodeType = "ApplicationStatus", CodeName = "Rejected", DisplayName = "Applicant Rejected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
            new MasterCode { Id = 108, CodeType = "ApplicationStatus", CodeName = "OfferSent", DisplayName = "Offer Sent", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 50 },
            //InterviewDecision
            new MasterCode { Id = 109, CodeType = "ApplicantEvaluation", CodeName = "Pending", DisplayName = "Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 110, CodeType = "ApplicantEvaluation", CodeName = "Selected", DisplayName = "Selected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 111, CodeType = "ApplicantEvaluation", CodeName = "Rejected", DisplayName = "Rejected", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
            //InterviewRound
            new MasterCode { Id = 112, CodeType = "InterviewRound", CodeName = "Pending", DisplayName = "Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 113, CodeType = "InterviewRound", CodeName = "Completed", DisplayName = "Completed", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 114, CodeType = "InterviewRound", CodeName = "FeedbackSubmitted", DisplayName = "Feedback Submitted", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
            new MasterCode { Id = 115, CodeType = "InterviewRound", CodeName = "Cancelled", DisplayName = "Cancelled", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
            new MasterCode { Id = 116, CodeType = "InterviewRound", CodeName = "Rescheduled", DisplayName = "Rescheduled", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 50 },
            new MasterCode { Id = 117, CodeType = "InterviewRound", CodeName = "NoShow", DisplayName = "No Show", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 60 },
            //Education
            new MasterCode { Id = 118, CodeType = "Education", CodeName = "10thOrSSC", DisplayName = "10th Grade / Secondary School Certificate (SSC)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 119, CodeType = "Education", CodeName = "12thOrHSC", DisplayName = "12th Grade / Higher Secondary Certificate (HSC)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 11 },
            new MasterCode { Id = 120, CodeType = "Education", CodeName = "Diploma", DisplayName = "Diploma (after 10th or 12th)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 12 },
            new MasterCode { Id = 121, CodeType = "Education", CodeName = "BA", DisplayName = "Bachelor of Arts (BA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 13 },
            new MasterCode { Id = 122, CodeType = "Education", CodeName = "BSc", DisplayName = "Bachelor of Science (BSc)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 14 },
            new MasterCode { Id = 123, CodeType = "Education", CodeName = "BCom", DisplayName = "Bachelor of Commerce (BCom)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 15 },
            new MasterCode { Id = 124, CodeType = "Education", CodeName = "BBA", DisplayName = "Bachelor of Business Administration (BBA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 16 },
            new MasterCode { Id = 125, CodeType = "Education", CodeName = "BCA", DisplayName = "Bachelor of Computer Applications (BCA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 17 },
            new MasterCode { Id = 126, CodeType = "Education", CodeName = "BE_BTech", DisplayName = "Bachelor of Engineering / Technology (BE/BTech)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 18 },
            new MasterCode { Id = 127, CodeType = "Education", CodeName = "BArch", DisplayName = "Bachelor of Architecture (BArch)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 19 },
            new MasterCode { Id = 128, CodeType = "Education", CodeName = "BPharm", DisplayName = "Bachelor of Pharmacy (BPharm)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 129, CodeType = "Education", CodeName = "BEd", DisplayName = "Bachelor of Education (BEd)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 21 },
            new MasterCode { Id = 130, CodeType = "Education", CodeName = "MA", DisplayName = "Master of Arts (MA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 22 },
            new MasterCode { Id = 131, CodeType = "Education", CodeName = "MSc", DisplayName = "Master of Science (MSc)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 23 },
            new MasterCode { Id = 132, CodeType = "Education", CodeName = "MCom", DisplayName = "Master of Commerce (MCom)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 24 },
            new MasterCode { Id = 133, CodeType = "Education", CodeName = "MBA", DisplayName = "Master of Business Administration (MBA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 25 },
            new MasterCode { Id = 134, CodeType = "Education", CodeName = "MCA", DisplayName = "Master of Computer Applications (MCA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 26 },
            new MasterCode { Id = 135, CodeType = "Education", CodeName = "ME_MTech", DisplayName = "Master of Engineering / Technology (ME/MTech)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 27 },
            new MasterCode { Id = 136, CodeType = "Education", CodeName = "MArch", DisplayName = "Master of Architecture (MArch)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 28 },
            new MasterCode { Id = 137, CodeType = "Education", CodeName = "MPharm", DisplayName = "Master of Pharmacy (MPharm)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 29 },
            new MasterCode { Id = 138, CodeType = "Education", CodeName = "MEd", DisplayName = "Master of Education (MEd)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
            new MasterCode { Id = 139, CodeType = "Education", CodeName = "MPhil", DisplayName = "Master of Philosophy (MPhil)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 31 },
            new MasterCode { Id = 140, CodeType = "Education", CodeName = "PhD", DisplayName = "Doctor of Philosophy (PhD)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 32 },
            new MasterCode { Id = 141, CodeType = "Education", CodeName = "PostDoc", DisplayName = "Postdoctoral Research", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 33 },
            new MasterCode { Id = 142, CodeType = "Education", CodeName = "ITI", DisplayName = "ITI (Industrial Training Institute)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 34 },
            new MasterCode { Id = 143, CodeType = "Education", CodeName = "Polytechnic", DisplayName = "Polytechnic", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 35 },
            new MasterCode { Id = 144, CodeType = "Education", CodeName = "CA", DisplayName = "Chartered Accountant (CA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 36 },
            new MasterCode { Id = 145, CodeType = "Education", CodeName = "CS", DisplayName = "Company Secretary (CS)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 37 },
            new MasterCode { Id = 146, CodeType = "Education", CodeName = "CMA", DisplayName = "Cost and Management Accountant (CMA)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 38 },
            new MasterCode { Id = 147, CodeType = "Education", CodeName = "LLB", DisplayName = "Law Degree (LLB)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 39 },
            new MasterCode { Id = 148, CodeType = "Education", CodeName = "LLM", DisplayName = "Law Degree (LLM)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
            new MasterCode { Id = 149, CodeType = "Education", CodeName = "MBBS", DisplayName = "Medical Degree (MBBS)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 41 },
            new MasterCode { Id = 150, CodeType = "Education", CodeName = "BDS", DisplayName = "Medical Degree (BDS)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 42 },
            new MasterCode { Id = 151, CodeType = "Education", CodeName = "BAMS", DisplayName = "Medical Degree (BAMS)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 43 },
            new MasterCode { Id = 152, CodeType = "Education", CodeName = "BHMS", DisplayName = "Medical Degree (BHMS)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 44 },
            new MasterCode { Id = 153, CodeType = "Education", CodeName = "MD", DisplayName = "Medical Degree (MD)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 45 },
            new MasterCode { Id = 154, CodeType = "Education", CodeName = "MS", DisplayName = "Medical Degree (MS)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 46 },
            new MasterCode { Id = 155, CodeType = "Education", CodeName = "AssociateDegree", DisplayName = "Associate Degree", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 47 },
            new MasterCode { Id = 156, CodeType = "Education", CodeName = "GED", DisplayName = "GED (General Educational Development)", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 48 },
            new MasterCode { Id = 157, CodeType = "Education", CodeName = "Other", DisplayName = "Other", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 49 },
            //Identification type
            new MasterCode { Id = 158, CodeType = "IdentificationType", CodeName = "Aadhaar", DisplayName = "Aadhaar Card", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 159, CodeType = "IdentificationType", CodeName = "UAN", DisplayName = "UAN", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 160, CodeType = "IdentificationType", CodeName = "Passport", DisplayName = "Passport", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 30 },
            new MasterCode { Id = 161, CodeType = "IdentificationType", CodeName = "DrivingLicense", DisplayName = "Driving License", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 40 },
            new MasterCode { Id = 162, CodeType = "IdentificationType", CodeName = "VoterID", DisplayName = "Voter ID", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 50 },
            new MasterCode { Id = 167, CodeType = "IdentificationType", CodeName = "GovtID", DisplayName = "Government Issued ID", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 60 },
            new MasterCode { Id = 173, CodeType = "IdentificationType", CodeName = "Other", DisplayName = "Other", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 70 }
        };

        public static List<MasterCode> StatesMasterCodes => new()
        {
            //States
            new MasterCode { Id = 175, CodeType = "State", CodeName = "AR", DisplayName = "Arunachal Pradesh", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 2 },
            new MasterCode { Id = 176, CodeType = "State", CodeName = "AS", DisplayName = "Assam", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 3 },
            new MasterCode { Id = 177, CodeType = "State", CodeName = "BR", DisplayName = "Bihar", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 4 },
            new MasterCode { Id = 178, CodeType = "State", CodeName = "CG", DisplayName = "Chhattisgarh", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 5 },
            new MasterCode { Id = 179, CodeType = "State", CodeName = "GA", DisplayName = "Goa", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 6 },
            new MasterCode { Id = 180, CodeType = "State", CodeName = "GJ", DisplayName = "Gujarat", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 7 },
            new MasterCode { Id = 181, CodeType = "State", CodeName = "HR", DisplayName = "Haryana", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 8 },
            new MasterCode { Id = 182, CodeType = "State", CodeName = "HP", DisplayName = "Himachal Pradesh", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 9 },
            new MasterCode { Id = 183, CodeType = "State", CodeName = "JH", DisplayName = "Jharkhand", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 184, CodeType = "State", CodeName = "KA", DisplayName = "Karnataka", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 11 },
            new MasterCode { Id = 185, CodeType = "State", CodeName = "KL", DisplayName = "Kerala", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 12 },
            new MasterCode { Id = 186, CodeType = "State", CodeName = "MP", DisplayName = "Madhya Pradesh", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 13 },
            new MasterCode { Id = 187, CodeType = "State", CodeName = "MH", DisplayName = "Maharashtra", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 14 },
            new MasterCode { Id = 188, CodeType = "State", CodeName = "MN", DisplayName = "Manipur", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 15 },
            new MasterCode { Id = 189, CodeType = "State", CodeName = "ML", DisplayName = "Meghalaya", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 16 },
            new MasterCode { Id = 190, CodeType = "State", CodeName = "MZ", DisplayName = "Mizoram", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 17 },
            new MasterCode { Id = 191, CodeType = "State", CodeName = "NL", DisplayName = "Nagaland", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 18 },
            new MasterCode { Id = 192, CodeType = "State", CodeName = "OD", DisplayName = "Odisha", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 19 },
            new MasterCode { Id = 193, CodeType = "State", CodeName = "PB", DisplayName = "Punjab", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
            new MasterCode { Id = 194, CodeType = "State", CodeName = "RJ", DisplayName = "Rajasthan", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 21 },
            new MasterCode { Id = 195, CodeType = "State", CodeName = "SK", DisplayName = "Sikkim", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 22 },
            new MasterCode { Id = 196, CodeType = "State", CodeName = "TN", DisplayName = "Tamil Nadu", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 23 },
            new MasterCode { Id = 197, CodeType = "State", CodeName = "TS", DisplayName = "Telangana", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 24 },
            new MasterCode { Id = 198, CodeType = "State", CodeName = "TR", DisplayName = "Tripura", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 25 },
            new MasterCode { Id = 199, CodeType = "State", CodeName = "UK", DisplayName = "Uttarakhand", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 26 },
            new MasterCode { Id = 200, CodeType = "State", CodeName = "UP", DisplayName = "Uttar Pradesh", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 27 },
            new MasterCode { Id = 201, CodeType = "State", CodeName = "WB", DisplayName = "West Bengal", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 28 },
            new MasterCode { Id = 202, CodeType = "State", CodeName = "OTHER", DisplayName = "Other", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 28 },
        };

        public static List<MasterCode> CountriesMasterCodes => new()
        {       
            //Countries 
            new MasterCode { Id = 203, CodeType = "Country", CodeName = "IN", DisplayName = "India", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 204, CodeType = "Country", CodeName = "OTHER", DisplayName = "Other", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 20 },
        };

        public static List<MasterCode> CitiesMasterCodes => new()
        {
            //Cities
            new MasterCode { Id = 205, CodeType = "City", CodeName = "Ahmedabad", DisplayName = "Ahmedabad", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 1 },
            new MasterCode { Id = 206, CodeType = "City", CodeName = "Bengaluru", DisplayName = "Bengaluru", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 2 },
            new MasterCode { Id = 207, CodeType = "City", CodeName = "Bhopal", DisplayName = "Bhopal", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 3 },
            new MasterCode { Id = 208, CodeType = "City", CodeName = "Chandigarh", DisplayName = "Chandigarh", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 4 },
            new MasterCode { Id = 209, CodeType = "City", CodeName = "Chennai", DisplayName = "Chennai", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 5 },
            new MasterCode { Id = 210, CodeType = "City", CodeName = "Coimbatore", DisplayName = "Coimbatore", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 6 },
            new MasterCode { Id = 211, CodeType = "City", CodeName = "Delhi", DisplayName = "Delhi", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 7 },
            new MasterCode { Id = 212, CodeType = "City", CodeName = "Hyderabad", DisplayName = "Hyderabad", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 8 },
            new MasterCode { Id = 213, CodeType = "City", CodeName = "Indore", DisplayName = "Indore", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 9 },
            new MasterCode { Id = 214, CodeType = "City", CodeName = "Jaipur", DisplayName = "Jaipur", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 10 },
            new MasterCode { Id = 215, CodeType = "City", CodeName = "Kanpur", DisplayName = "Kanpur", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 11 },
            new MasterCode { Id = 216, CodeType = "City", CodeName = "Kolkata", DisplayName = "Kolkata", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 12 },
            new MasterCode { Id = 217, CodeType = "City", CodeName = "Lucknow", DisplayName = "Lucknow", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 13 },
            new MasterCode { Id = 218, CodeType = "City", CodeName = "Mumbai", DisplayName = "Mumbai", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 14 },
            new MasterCode { Id = 219, CodeType = "City", CodeName = "Nagpur", DisplayName = "Nagpur", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 15 },
            new MasterCode { Id = 220, CodeType = "City", CodeName = "Pune", DisplayName = "Pune", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 16 },
            new MasterCode { Id = 221, CodeType = "City", CodeName = "Surat", DisplayName = "Surat", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 17 },
            new MasterCode { Id = 222, CodeType = "City", CodeName = "Visakhapatnam", DisplayName = "Visakhapatnam", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 18 },
            new MasterCode { Id = 223, CodeType = "City", CodeName = "Other", DisplayName = "Other", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 19 },
        };

        public static List<MasterCode> OtherMasterCodes => new()
        { 
            //ApplicationStatus
            new MasterCode { Id = 224, CodeType = "ApplicationStatus", CodeName = "EvaluationPending", DisplayName = "Applicant Evaluation Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 60 },
            new MasterCode { Id = 225, CodeType = "ApplicationStatus", CodeName = "OfferAcceptancePending", DisplayName = "Offer Acceptance Pending", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 70 },
            new MasterCode { Id = 226, CodeType = "ApplicationStatus", CodeName = "OfferAcceptedJoiningPending", DisplayName = "Offer Accepted But Pending For Joining", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 80 },
            new MasterCode { Id = 227, CodeType = "ApplicationStatus", CodeName = "OfferAcceptedButNotJoin", DisplayName = "Offer Accepted But Did Not Join", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 90 },
            new MasterCode { Id = 228, CodeType = "ApplicationStatus", CodeName = "ResentOffered", DisplayName = "Offer Resent", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 100 },
            new MasterCode { Id = 229, CodeType = "ApplicationStatus", CodeName = "ApplicantDeclinedOffer", DisplayName = "Applicant Declined Offer", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 110 },
            new MasterCode { Id = 230, CodeType = "ApplicationStatus", CodeName = "OfferRevoked", DisplayName = "Offer Revoked", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 120 },
            new MasterCode { Id = 231, CodeType = "ApplicationStatus", CodeName = "OfferWithdrawn", DisplayName = "Offer Withdrawn", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 130 },
            new MasterCode { Id = 232, CodeType = "ApplicationStatus", CodeName = "Joined", DisplayName = "Joined", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 140 },
            new MasterCode { Id = 234, CodeType = "ApplicationStatus", CodeName = "PreparingOffer", DisplayName = "Preparing Offer Letter", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 150 },
            new MasterCode { Id = 235, CodeType = "ApplicationStatus", CodeName = "OfferOnHold", DisplayName = "Offer On Hold", CreatedBy = 1, CreatedOn = DateTime.Now, ModifiedBy = 1, ModifiedOn = DateTime.Now, IsActive = true, SortOrder = 160 },
        };

        public static void SeedMasterCodes(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MasterCode>().HasData(MasterCodes);
            modelBuilder.Entity<MasterCode>().HasData(StatesMasterCodes);
            modelBuilder.Entity<MasterCode>().HasData(CountriesMasterCodes);
            modelBuilder.Entity<MasterCode>().HasData(CitiesMasterCodes);
            modelBuilder.Entity<MasterCode>().HasData(OtherMasterCodes);
        }
    }
}