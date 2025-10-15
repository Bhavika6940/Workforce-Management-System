import { createAsyncThunk } from "@reduxjs/toolkit";
import { applicantService } from "../../../infrastructure/services/applicantService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { GetAllFilterApplicantsDto, GetApplicantDto, EditApplicantDto, LinkApplicantDto, TrackApplicantDto, GetAllApplicantsDto, GetAllLinkedJobApplicantsDto, ChangeApplicantStatusDto } from "../../../domain/dto/applicant.dto";

export const fetchAllFilterApplicants = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllFilterApplicantsDto>>, PaginatedApiParams>(
    "applicants/fetchAllFilterApplicants",
    async (params, {rejectWithValue}) => {
        try {
            return await applicantService.getAllFilterApplicants(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const fetchAllApplicant = createAsyncThunk<ApiResponse<GetAllApplicantsDto[]>>(
    "applicants/fetchAllApplicant",
    async (_, {rejectWithValue}) => {
        try {
           return await applicantService.getAllApplicants();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
)

export const fetchAllLinkedJobApplicants = createAsyncThunk<ApiResponse<GetAllLinkedJobApplicantsDto[]>>(
    "applicants/fetchAllLinkJobApplicant",
    async (_, {rejectWithValue}) => {
        try {
           return await applicantService.getAllLinkedJobApplicants();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
)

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

export const changeApplicantStatus = createAsyncThunk<ApiResponse<number>, ChangeApplicantStatusDto>(
    "applicants/changeStatus",
    async (dto, {rejectWithValue}) => {
        try {
            return await applicantService.changeApplicantStatus(dto);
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