import type { GetJobDto } from "./job.dto";

export interface GetAllApplicantEvaluationsDto {
    id: number;
    hiringManagerId: number;
    hiringManagerName: string;
    applicantName: string;
    jobCode: string;
    status: string;
    rejectionReason: string;
}

export interface GetAllEvaluatedApplicants {
    applicantId: number;
    applicantName: string;
    job: GetJobDto;
}

export interface GetApplicantEvaluationDto {
    id: number;
    hiringManagerId: number;
    hiringManagerName: string;
    applicantName: string;
    jobCode: string;
    statusCodeId: number;
    status: string;
    rejectionReason: string;
    isActive: boolean;
}

export interface CreateApplicantEvaluationDto {
    hiringManagerId: number;
    applicantId: number;
    jobId: number;
}

export interface EditApplicantEvaluationDto {
    id: number;
    hiringManagerId: number;
    statusCodeId: number;
    isActive: boolean;
}

export interface ChnageApplicantEvaluationStatusDto {
    id: number;
    statusCodeId: number;
    rejectionReason?: string;
}