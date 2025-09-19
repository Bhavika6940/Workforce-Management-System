import { createAsyncThunk } from "@reduxjs/toolkit";
import { applicantService } from "../../../infrastructure/services/applicantService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateApplicantDto, GetAllApplicantsDto, GetApplicantDto, EditApplicantDto } from "../../../domain/dto/applicant.dto";

export const fetchAllApplicants = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllApplicantsDto>>, PaginatedApiParams>(
    "applicants/fetchAll",
    async (params, {rejectWithValue}) => {
        try {
            return await applicantService.getApplicants(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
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
            return rejectWithValue(error.message);    
        }
    }
);

export const createApplicant = createAsyncThunk<ApiResponse<number>, CreateApplicantDto>(
    "applicants/create",
    async (dto: CreateApplicantDto, {rejectWithValue}) => {
        try {
            return await applicantService.createApplicant(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const updateApplicant = createAsyncThunk<ApiResponse<number>, EditApplicantDto>(
    "applicants/edit",
    async (dto: EditApplicantDto, {rejectWithValue}) => {
        try {
            return await applicantService.updateApplicant(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const deleteApplicant = createAsyncThunk<ApiResponse<number>, number>(
    "applicants/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await applicantService.deleteApplicant(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);