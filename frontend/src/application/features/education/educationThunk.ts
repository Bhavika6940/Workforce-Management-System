import { createAsyncThunk } from "@reduxjs/toolkit";
import { educationService } from "../../../infrastructure/services/educationService";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import type { GetEducationDto, CreateEducationDto, EditEducationDto } from "../../../domain/dto/education.dto";

export const fetchByApplicantId = createAsyncThunk<ApiResponse<GetEducationDto[]>, string>(
    "educations/fetchByApplicant",
    async (id, {rejectWithValue}) => {
        try {
           return await educationService.getByApplicantId(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchEducation = createAsyncThunk<ApiResponse<GetEducationDto>, string>(
    "educations/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await educationService.getEducation(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const createEducation = createAsyncThunk<ApiResponse<number>, CreateEducationDto>(
    "educations/create",
    async (dto: CreateEducationDto, {rejectWithValue}) => {
        try {
            return await educationService.createEducation(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const updateEducation = createAsyncThunk<ApiResponse<number>, EditEducationDto>(
    "educations/edit",
    async (dto: EditEducationDto, {rejectWithValue}) => {
        try {
            return await educationService.updateEducation(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const deleteEducation = createAsyncThunk<ApiResponse<number>, number>(
    "educations/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await educationService.deleteEducation(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);