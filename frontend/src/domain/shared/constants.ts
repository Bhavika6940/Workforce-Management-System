export const MasterCodeTypeConstant = {
    JobStatus: "JobStatus",
    ApplicationStatus: "ApplicationStatus",
    ApplicantEvaluation: "ApplicantEvaluation",
    InterviewRound: "InterviewRound"
} as const;


export const MasterCodeIdConstant = {
    REJECTED_STATUS_ID: 111
} as const

export const DashboardConstant = {
   TotalUsers: "TotalUsers",
   OpenJobs: "OpenJobs",
   ApplicantEvaluations: "ApplicantEvaluations",
   TotalApplicants: "TotalApplicants",
   PendingInterviews: "PendingInterviews", 
   UpcomingInterviews: "UpcomingInterviews",
} as const