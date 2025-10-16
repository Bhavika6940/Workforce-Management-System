export const RoleConstant = {
    Admin: "Admin",
    HRManager: "HRManager",
    HiringManager: "HiringManager",
    Interviewer: "Interviewer"
} 

export const MasterCodeTypeConstant = {
    JobStatus: "JobStatus",
    ApplicationStatus: "ApplicationStatus",
    Education: "Education",
    ApplicantEvaluation: "ApplicantEvaluation",
    InterviewRound: "InterviewRound",
    IdentificationType: "IdentificationType",
    City: "City",
    State: "State",
    Country: "Country",
} as const;

export const MasterCodeIdConstant = {
    REJECTED_STATUS_ID: 111,
    IDENTIFICATION_AADHAR: 158,
    IDENTIFICATION_UAN: 159,
    IDENTIFICATION_PASSPORT: 160,
    OTHER_STATE: 202,
    OTHER_COUNTRY: 204,
    OTHER_CITY: 223 
} as const

export const DashboardConstant = {
   TotalUsers: "TotalUsers",
   OpenJobs: "OpenJobs",
   ApplicantEvaluations: "ApplicantEvaluations",
   TotalApplicants: "TotalApplicants",
   PendingInterviews: "PendingInterviews", 
   UpcomingInterviews: "UpcomingInterviews",
} as const

export const PERMISSIONSCONSTANT = {
    USER: {
        VIEWALL:"USER_VIEWALL",
        VIEW:"USER_VIEW",
        CREATE:"USER_CREATE",
        EDIT:"USER_EDIT",
        DELETE:"USER_DELETE"
    },
    JOB: {
        VIEWALL:"JOB_VIEWALL",
        VIEW:"JOB_VIEW",
        CREATE:"JOB_CREATE",
        EDIT:"JOB_EDIT",
        DELETE:"JOB_DELETE",
        SETSTATUS:"JOB_SETSTATUS"
    },
    APPLICANT: {
        VIEWALL:"APPLICANT_VIEWALL",
        VIEW:"APPLICANT_VIEW",
        TRACK:"APPLICANT_TRACK",
        LINK:"APPLICANT_LINK",
        CREATE:"APPLICANT_CREATE",
        EDIT:"APPLICANT_EDIT",
        DELETE:"APPLICANT_DELETE",
        CHANGE_STATUS:"APPLICANT_CHANGE_STATUS",
    },
    RESUME: {
        UPLOAD:"RESUME_UPLOAD",
        VIEW:"RESUME_VIEW",
        DOWNLOAD:"RESUME_DOWNLOAD"
    },
    COVERLETTER: {
        UPLOAD:"COVERLETTER_UPLOAD",
        VIEW:"COVERLETTER_VIEW",
        DOWNLOAD:"COVERLETTER_DOWNLOAD"
    },
    INTERVIEWSCHEDULE: {
        VIEWALL:"INTERVIEWSCHEDULE_VIEWALL",
        VIEW:"INTERVIEWSCHEDULE_VIEW",
        FEEDBACK:"INTERVIEWSCHEDULE_FEEDBACK",
        CREATE:"INTERVIEWSCHEDULE_CREATE",
        UPDATE:"INTERVIEWSCHEDULE_UPDATE",
        DELETE:"INTERVIEWSCHEDULE_DELETE"
    },
    REPORT: {
        VIEWOPENPOSITION:"REPORT_VIEWOPENPOSITION",
    },
    MASTERCODE: {
        VIEWALL:"MASTERCODE_VIEWALL",
        VIEW:"MASTERCODE_VIEW",
        CREATE:"MASTERCODE_CREATE",
        UPDATE:"MASTERCODE_UPDATE",
        DELETE:"MASTERCODE_DELETE"
    },
    ROLE: {
        VIEWALL:"ROLE_VIEWALL",
        VIEW:"ROLE_VIEW",
        CREATE:"ROLE_CREATE",
        UPDATE:"ROLE_UPDATE",
        DELETE:"ROLE_DELETE"
    },
    APPLICANTEVALUATION: {
        VIEWALL:"APPLICANTEVALUATION_VIEWALL",
        VIEW:"APPLICANTEVALUATION_VIEW",
        ASSIGN:"APPLICANTEVALUATION_ASSIGN",
        UPDATE:"APPLICANTEVALUATION_UPDATE",
        DELETE:"APPLICANTEVALUATION_DELETE",
        CHANGE_STATUS:"APPLICANTEVALUATION_CHANGE_STATUS",
    }
} as const

export const MAX_INTERVIEW_SCHEDULE_TIME = 4 * 60 * 60 * 1000;




