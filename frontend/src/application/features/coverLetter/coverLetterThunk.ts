import { createAsyncThunk } from "@reduxjs/toolkit";
import { coverLetterService } from "../../../infrastructure/services/coverLetterSerivce";
import type { FileDto, FileUploadDto } from "../../../domain/dto/file.dto";
import type { ApiResponse } from "../../../domain/shared/apiResponse";

export const fetchUploadCoverLetter = createAsyncThunk<ApiResponse<number>, FileUploadDto>(
    "coverLetter/upload",
    async (dto, {rejectWithValue}) => {
        try {
            return await coverLetterService.uploadCoverLetter(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const fetchViewCoverLetter = createAsyncThunk(
  "coverLetter/view",
  async (applicantId: string, { rejectWithValue }) => {
    try {
        const response : FileDto = await coverLetterService.viewCoverLetter(applicantId);
        const blob = response.blob;
        const url = window.URL.createObjectURL(blob);
        window.open(url, "_blank");
        return "CoverLetter Viewed Successfully.";
    } 
    catch (error: any) {
      return rejectWithValue("View CoverLetter Failed.");
    }
  }
);

export const fetchDownloadCoverLetter = createAsyncThunk(
  "coverLetter/download",
   async (applicantId: string, { rejectWithValue }) => {
    try {
        const response : FileDto = await coverLetterService.downloadCoverLetter(applicantId);
        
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
        a.download = response.fileName || "CoverLetter.pdf"; 
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        return "CoverLetter download succcessfully";
    } 
    catch (error: any) {
        return rejectWithValue("CoverLetter download failed");
    }
  }
);