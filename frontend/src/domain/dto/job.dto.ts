export interface GetAllJobsDto {
    id: number;
    jobCode: string;
    title: string;
    department: string;
    location: string;
    jobDescription: string;
    salary: number;
    statusId: number;
    status: string;
}

export interface GetJobDto {
    id: number;
    jobCode: string;
    title: string;
    department: string;
    location: string;
    jobDescription: string;
    salary: number;
    statusId: number;
    status: string;
    isActive: boolean;
}

export interface CreateJobDto {
    jobCode: string;
    title: string;
    department: string;
    location: string;
    jobDescription: string;
    salary: number;
}

export interface EditJobDto {
    id: number;
    title: string;
    department: string;
    location: string;
    jobDescription: string;
    salary: number;
    isActive: boolean;
}

export interface SetJobStatusDto {
    id: number;
    jobCode: string;
    statusId: number;
    statusCodeType: string;
}

export interface JobCodesDto {
    id: number;
    jobCode: string;
}