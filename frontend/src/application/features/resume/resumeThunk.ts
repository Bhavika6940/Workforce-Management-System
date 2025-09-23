import { createAsyncThunk } from "@reduxjs/toolkit";
import { resumeService } from "../../../infrastructure/services/resumeSerivce";
import type { FileDto, ResumeUploadDto } from "../../../domain/dto/file.dto";
import type { ApiResponse } from "../../../domain/shared/apiResponse";

export const fetchUploadResume = createAsyncThunk<ApiResponse<number>, ResumeUploadDto>(
    "resume/upload",
    async (dto, {rejectWithValue}) => {
        try {
            return await resumeService.uploadResume(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const fetchViewResume = createAsyncThunk(
  "resume/view",
  async (applicantId: string, { rejectWithValue }) => {
    try {
        const response : FileDto = await resumeService.viewResume(applicantId);
        const blob = response.blob;
        const url = window.URL.createObjectURL(blob);
        window.open(url, "_blank");
        return "Resume Viewed Successfully.";
    } 
    catch (error: any) {
      return rejectWithValue("View Resume Failed.");
    }
  }
);

export const fetchDownloadResume = createAsyncThunk(
  "resume/download",
   async (applicantId: string, { rejectWithValue }) => {
    try {
        const response : FileDto = await resumeService.downloadResume(applicantId);
        
        // Check if the blob is a valid file type
        if (
        response.blob.type !== "application/pdf" &&
        response.blob.type !== "application/msword" &&
        response.blob.type !== "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        ) 
        {
            return "File not found or invalid file type.";
        }

        const url = URL.createObjectURL(response.blob); 
        const a = document.createElement("a");
        a.href = url;
        a.download = response.fileName || "resume.pdf"; 
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        return "Resume download succcessfully";
    } 
    catch (error: any) {
        return rejectWithValue("Resume download failed");
    }
  }
);