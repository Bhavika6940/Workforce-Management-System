export interface ResumeUploadDto {
    applicantId: number;
    file: File;
}

export interface CoverletterUploadDto {
    applicantId: number;
    file: File;
}

export interface FileDto {
    blob: Blob;
    fileName: string;
}
