namespace JobPortal.Domain.Constants
{
    public static class JobStatusCodes 
    {
       public const int Open = 101;
       public const int Closed = 102;
       public const int OnHold = 103;
    }

    public static class ApplicationStatusCodes
    {
        public const int Applied = 104;
        public const int Interviewing = 105;
        public const int Selected = 106;
        public const int Rejected = 107;
        public const int EvaluationPending = 224;
        public const int Joined = 232;
    }

    public static class ApplicantEvaluationCodes
    {
        public const int Pending = 109;
        public const int Selected = 110;
        public const int Rejected = 111;
    }

    public static class InterviewRoundCodes
    {
        public const int Pending = 112;
        public const int Completed = 113;
        public const int FeedbackSubmitted = 114;
        public const int Cancelled = 115;
        public const int Rescheduled = 116;
        public const int NoShow = 117;
    }
}
