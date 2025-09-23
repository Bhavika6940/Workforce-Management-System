import api from "../../infrastructure/api/apiClient";
import type { FileUploadDto } from "../../domain/dto/file.dto";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const coverLetterService = {   
    async uploadCoverLetter(dto: FileUploadDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/coverLetter/upload", dto);
        return res.data;
    },
  
    async viewCoverLetter(applicantId: string): Promise<{ blob: Blob; fileName: string }> {
        const response = await api.get(`/api/coverLetter/view/${applicantId}`, {
            responseType: "blob",
        });

         // Extract filename from headers if available
        let fileName = "coverLetter.pdf";
        const disposition = response.headers["content-disposition"];
        if (disposition && disposition.includes("fileName=")) {
            fileName = disposition.split("fileName=")[1].replace(/"/g, "");
        }
        return {
            blob: response.data,     
            fileName: fileName,
        };
    },

    async downloadCoverLetter(applicantId: string): Promise<{ blob: Blob; fileName: string }> {
        const response = await api.get(`/api/coverLetter/download/${applicantId}`, {
            responseType: "blob",
        });

        // Extract filename from headers if available
        let fileName = "coverLetter.pdf";
        const disposition = response.headers["content-disposition"];
        if (disposition && disposition.includes("fileName=")) {
            fileName = disposition.split("fileName=")[1].replace(/"/g, "");
        }
        return {
            blob: response.data,     
            fileName: fileName,
        };
    }

}