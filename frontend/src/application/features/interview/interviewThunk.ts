import { createAsyncThunk } from "@reduxjs/toolkit";
import { interviewService } from "../../../infrastructure/services/interviewService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateInterviewDto, GetAllFilterInterviewsDto, GetInterviewDto, EditInterviewDto, GetAllInterviewsDto, RequestInterviewScheduleDto, InterviewFeedbackDto } from "../../../domain/dto/interview.dto";

export const fetchAllFilterInterviews = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllFilterInterviewsDto>>, PaginatedApiParams>(
    "interviews/fetchAllFilterInterviews",
    async (params, {rejectWithValue}) => {
        try {
            return await interviewService.getAllFilterInterviews(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchAllInterviews = createAsyncThunk<ApiResponse<GetAllInterviewsDto[]>>(
    "interviews/fetchAllInterviews",
    async (_, {rejectWithValue}) => {
        try {
           return await interviewService.getAllInterviews();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchInterview = createAsyncThunk<ApiResponse<GetInterviewDto>, RequestInterviewScheduleDto>(
    "interviews/fetchSingle",
    async (dto, {rejectWithValue}) => {
        try {
           return await interviewService.getInterview(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const addInterviewFeedback = createAsyncThunk<ApiResponse<number>, InterviewFeedbackDto>(
    "interviews/feedback",
    async (dto: InterviewFeedbackDto, {rejectWithValue}) => {
        try {
            return await interviewService.addInterviewFeedback(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const createInterview = createAsyncThunk<ApiResponse<number>, CreateInterviewDto>(
    "interviews/create",
    async (dto: CreateInterviewDto, {rejectWithValue}) => {
        try {
            return await interviewService.createInterview(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const updateInterview = createAsyncThunk<ApiResponse<number>, EditInterviewDto>(
    "interviews/edit",
    async (dto: EditInterviewDto, {rejectWithValue}) => {
        try {
            return await interviewService.updateInterview(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const deleteInterview = createAsyncThunk<ApiResponse<number>, number>(
    "interviews/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await interviewService.deleteInterview(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);