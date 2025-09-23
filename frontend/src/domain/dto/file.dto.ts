export interface FileUploadDto {
    applicantId: number;
    file: File;
}

export interface FileDto {
    blob: Blob;
    fileName: string;
}
