import { createAsyncThunk } from "@reduxjs/toolkit";
import { applicantService } from "../../../infrastructure/services/applicantService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { GetAllApplicantsDto, GetApplicantDto, EditApplicantDto, LinkApplicantDto, TrackApplicantDto } from "../../../domain/dto/applicant.dto";

export const fetchAllApplicants = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllApplicantsDto>>, PaginatedApiParams>(
    "applicants/fetchAll",
    async (params, {rejectWithValue}) => {
        try {
            return await applicantService.getApplicants(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const fetchApplicant = createAsyncThunk<ApiResponse<GetApplicantDto>, string>(
    "applicants/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await applicantService.getApplicant(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const linkApplicant = createAsyncThunk<ApiResponse<number>, LinkApplicantDto>(
    "applicants/link",
    async (dto, {rejectWithValue}) => {
        try {
            return await applicantService.linkApplicant(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const trackApplicant = createAsyncThunk<ApiResponse<TrackApplicantDto>, string>(
    "applicants/track",
    async (id, {rejectWithValue}) => {
        try {
            return await applicantService.trackApplicant(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const createApplicant = createAsyncThunk<ApiResponse<number>, FormData>(
    "applicants/create",
    async (formData, {rejectWithValue}) => {
        try {
            return await applicantService.createApplicant(formData);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const updateApplicant = createAsyncThunk<ApiResponse<number>, EditApplicantDto>(
    "applicants/edit",
    async (dto, {rejectWithValue}) => {
        try {
            return await applicantService.updateApplicant(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const deleteApplicant = createAsyncThunk<ApiResponse<number>, number>(
    "applicants/delete",
    async (id, {rejectWithValue}) => {
        try {
            return  await applicantService.deleteApplicant(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);