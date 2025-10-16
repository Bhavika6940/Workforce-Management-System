import type { GetJobDto } from "./job.dto";

export interface GetAllFilterApplicantsDto {
    id: number;
    firstName: string;
    middleName: string;
    lastName: string;
    email: string;
    phone: string;
    alternatePhone?: string;
    dob: string;
    pan: string;
    identificationId: number;
    identification: string;
    identificationNumber: string;
    addressLine1: string;
    addressLine2: string;
    cityId: number;
    city: string;
    otherCity: string;
    pinCode: string;
    stateId: number;
    state: string;
    otherState: string;
    countryId: number;
    country: string;
    otherCountry: string;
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
    alternatePhone: string;
    dob: string;
    pan: string;
    identificationId: number;
    identification: string;
    identificationNumber: string;
    addressLine1: string;
    addressLine2?: string;
    cityId: number;
    city: string;
    otherCity?: string;
    pinCode: string;
    stateId: number;
    state: string
    otherState: string;
    countryId: number;
    country: string;
    otherCountry: string;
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
    dob: string;
    pan: string;
    identificationId: number;
    identificationNumber: string;
    addressLine1: string;
    addressLine2?: string;
    cityId: number;
    otherCity?: string;
    pinCode: string;
    stateId: number;
    otherState?: string;
    countryId: number;
    otherCountry?: string;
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
    alternatePhone: string;
    dob: Date;
    pan: string;
    identificationId: number;
    identificationNumber: string;
    addressLine1: string;
    addressLine2?: string;
    cityId: number;
    otherCity?: string;
    pinCode: string;
    stateId: number;
    otherState?: string;
    countryId: number;
    otherCountry?: string;
    technologyStack: string;
    totalExperience: number;
}

export interface LinkApplicantDto {
    applicantId: number;
    jobId: number;
}

export interface ChangeApplicantStatusDto {
    applicantId: number;
    statusCodeId: number;
}

export interface TrackApplicantDto {
    applicantId: number;
    applicantName: string; 
    jobCode: number;
    status: string;
}