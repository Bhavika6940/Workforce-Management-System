import { createAsyncThunk } from "@reduxjs/toolkit";
import { applicantEvaluationService } from "../../../infrastructure/services/applicantEvaluationService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateApplicantEvaluationDto, GetAllApplicantEvaluationsDto, GetApplicantEvaluationDto, EditApplicantEvaluationDto, GetAllEvaluatedApplicants, ChnageApplicantEvaluationStatusDto } from "../../../domain/dto/applicantEvaluation.dto";

export const fetchAllFilterApplicantEvaluations = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllApplicantEvaluationsDto>>, PaginatedApiParams>(
    "applicantEvaluations/fetchAll",
    async (params, {rejectWithValue}) => {
        try {
            return await applicantEvaluationService.getAllFilterApplicantEvaluations(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchAllEvaluatedApplicants = createAsyncThunk<ApiResponse<GetAllEvaluatedApplicants[]>>(
    "applicants/fetchAllEvaluatedApplicants",
    async (_, {rejectWithValue}) => {
        try {
           return await applicantEvaluationService.getAllEvaluatedApplicants();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
)

export const fetchApplicantEvaluation = createAsyncThunk<ApiResponse<GetApplicantEvaluationDto>, string>(
    "applicantEvaluations/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await applicantEvaluationService.getApplicantEvaluation(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const changeApplicantEvaluation = createAsyncThunk<ApiResponse<number>, ChnageApplicantEvaluationStatusDto>(
    "applicantEvaluations/change",
    async (dto: ChnageApplicantEvaluationStatusDto, {rejectWithValue}) => {
        try {
            return await applicantEvaluationService.changeApplicantEvaluation(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const createApplicantEvaluation = createAsyncThunk<ApiResponse<number>, CreateApplicantEvaluationDto>(
    "applicantEvaluations/create",
    async (dto: CreateApplicantEvaluationDto, {rejectWithValue}) => {
        try {
            return await applicantEvaluationService.createApplicantEvaluation(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const updateApplicantEvaluation = createAsyncThunk<ApiResponse<number>, EditApplicantEvaluationDto>(
    "applicantEvaluations/edit",
    async (dto: EditApplicantEvaluationDto, {rejectWithValue}) => {
        try {
            return await applicantEvaluationService.updateApplicantEvaluation(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message || "Something went wrong");    
        }
    }
);

export const deleteApplicantEvaluation = createAsyncThunk<ApiResponse<number>, number>(
    "applicantEvaluations/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await applicantEvaluationService.deleteApplicantEvaluation(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);