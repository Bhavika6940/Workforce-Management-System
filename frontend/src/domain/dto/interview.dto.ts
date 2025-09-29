export interface InterviewRounds {
    id: number;
    interviewerName: string;
    interviewRoundNumber: string;
    interviewerId: number;
    interviewDateFormatted: string;
    interviewDetails: string;
    feedback: string;
    rating: string;
    statusCodeId: number;
    status: string;
}

export interface GetAllFilterInterviewsDto {
    id: number;
    applicantId: number;
    applicantName: string;
    jobCode: string;
    interviewRounds: InterviewRounds[];
}

export interface FlatDataGridInterviewsDto {
    id: number;
    interviewScheduleId: number;
    applicantId: number;
    applicantName: string;
    jobCode: string;
    //Interview Round 
    interviewRoundId: number;
    interviewerName: string;
    interviewRoundNumber: string;
    interviewerId: number;
    interviewDateFormatted: string;
    interviewDetails: string;
    feedback: string;
    rating: string;
    StatusCodeId: number;
    status: string;
}

export interface GetAllInterviewsDto {
    id: number;
    fullName: string;
    email: string;
}

export interface RequestInterviewScheduleDto {
    id: number;
    interviewRoundNumber: number;
}

export interface GetInterviewDto {
    id: number;
    applicantName: string;
    jobCode: string;
    interviewRounds: InterviewRounds[];
}

export interface CreateInterviewDto {
    applicantId: number;
    jobId: number;
    interviewerId: number;
    interviewDate: string;
    interviewDetails: string;
}

export interface EditInterviewDto {
    id: number;
    interviewerId: number;
    interviewDate: string;
    interviewDetails: string;
    statusCodeId: number;
}

export interface InterviewFeedbackDto {
    id: number;
    feedback: string;
    rating: number;
}