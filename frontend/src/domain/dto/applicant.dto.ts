import type { GetJobDto } from "./job.dto";

export interface GetAllFilterApplicantsDto {
    id: number;
    firstName: string;
    middleName: string;
    lastName: string;
    email: string;
    phone: string;
    alternatePhone?: string;
    technologyStack: string;
    totalExperience: number;
    isLinkedToJob: boolean;
}

export interface GetAllApplicantsDto {
    id: number;
    applicantName: string;
    email: string;
}

export interface GetAllLinkedJobApplicantsDto {
    applicantId: number;
    applicantName: string;
    job: GetJobDto;
}

export interface GetApplicantDto {
    id: number;
    firstName: string;
    middleName: string;
    lastName: string;
    email: string;
    phone: string;
    alternatePhone?: string;
    technologyStack: string;
    totalExperience: number;
    isActive: boolean;
}

export interface CreateApplicantDto {
    firstName: string;
    middleName?: string;
    lastName: string;
    email: string;
    phone: string;
    alternatePhone?: string;
    technologyStack: string;
    totalExperience: number;
    resume: File;
    coverLetter: File;
}

export interface EditApplicantDto {
    id: number;
    firstName: string;
    middleName?: string;
    lastName: string;
    email: string;
    phone: string;
    alternatePhone?: string;
    technologyStack: string;
    totalExperience: number;
}

export interface LinkApplicantDto {
    applicantId: number;
    jobId: number;
}

export interface TrackApplicantDto {
    applicantId: number;
    applicantName: string; 
    jobCode: number;
    status: string;
}