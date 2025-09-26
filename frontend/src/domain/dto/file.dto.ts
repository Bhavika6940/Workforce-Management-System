export interface FileUploadDto {
    applicantId: number;
    file: File | null;
}

export interface FileDto {
    blob: Blob;
    fileName: string;
}
