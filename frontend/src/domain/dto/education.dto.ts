export interface GetEducationDto {
    id: number;
    applicantId: number;
    educationCodeId: number;
    educationType: string;
    specialization: string;
    schoolOrInstituteName: string;
    boardOrUniversity: string
    percentage: number;
    cgpa: number;
    grade: string;
    startDate: string;
    endDate: string;
}

export interface CreateEducationDto {
    applicantId: number;
    educationCodeId: number;
    specialization: string;
    schoolOrInstituteName: string;
    boardOrUniversity: string
    percentage?: number;
    cgpa?: number;
    grade?: string;
    startDate: string;
    endDate: string;
}

export interface EditEducationDto {
    id: number;
    specialization: string;
    schoolOrInstituteName: string;
    boardOrUniversity: string
    percentage: number;
    cgpa: number;
    grade: string;
    startDate: string;
    endDate: string;
}