export type DashboardModulesData = | UserData | JobData | ApplicantEvaluationsData | ApplicantData | PendingInterviewsData | UpcomingInterviewsData;

export interface DashboardModulesDto {
    name: string;
    displayName: string;
    data: DashboardModulesData; 
}

export interface GetDashboardDto {
   modules: DashboardModulesDto[]   
}

export interface UserData {
    totalUsers: number;
}

export interface JobData {
    openJobs: number;
}

export interface ApplicantEvaluationsData {
    applicantEvaluations: number;
}

export interface ApplicantData {
    totalApplicants: number;
}

export interface PendingInterviewsData {
    pendingInterviews: number;
}

export interface UpcomingInterviewsData {
    upcomingInterviews: number;
}