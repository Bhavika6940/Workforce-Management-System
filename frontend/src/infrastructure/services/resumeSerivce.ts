import api from "../../infrastructure/api/apiClient";
import type { ResumeUploadDto } from "../../domain/dto/file.dto";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const resumeService = {   
    async uploadResume(dto: ResumeUploadDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/resume/upload", dto);
        return res.data;
    },
  
    async viewResume(applicantId: string): Promise<{ blob: Blob; fileName: string }> {
        const response = await api.get(`/api/resume/view/${applicantId}`, {
            responseType: "blob",
        });
         // Extract filename from headers if available
        let fileName = "resume.pdf";
        const disposition = response.headers["content-disposition"];
        if (disposition && disposition.includes("fileName=")) {
            fileName = disposition.split("fileName=")[1].replace(/"/g, "");
        }

        return {
            blob: response.data,     
            fileName: fileName,
        };
        //return response.data;
    },

    async downloadResume(applicantId: string): Promise<{ blob: Blob; fileName: string }> {
        const response = await api.get(`/api/resume/download/${applicantId}`, {
            responseType: "blob",
        });

        // Extract filename from headers if available
        let fileName = "resume.pdf";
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