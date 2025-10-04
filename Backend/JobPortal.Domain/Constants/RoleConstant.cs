namespace JobPortal.Domain.Constants
{
    public class RoleConstant
    {
        public const string Admin = "Admin";
        public const string HRManager = "HRManager";
        public const string HiringManager = "HiringManager";
        public const string Interviewer = "Interviewer";
    }

    public class Policies
    {
        public const string AdminPolicy = "AdminPolicy";
        public const string HRPolicy = "HRPolicy";
        public const string HiringPolicy = "HiringPolicy";
        public const string AdminOrHRPolicy = "AdminOrHRPolicy";
    }
}