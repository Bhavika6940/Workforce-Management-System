import { createAsyncThunk } from "@reduxjs/toolkit";
import { jobService } from "../../../infrastructure/services/jobService";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../../domain/shared/apiResponse";
import type { CreateJobDto, GetAllJobsDto, GetJobDto, EditJobDto, SetJobStatusDto, JobCodesDto } from "../../../domain/dto/job.dto";

export const fetchAllFilterJobs = createAsyncThunk<ApiResponse<PaginatedResponse<GetAllJobsDto>>, PaginatedApiParams>(
    "jobs/fetchAll",
    async (params, {rejectWithValue}) => {
        try {
            return await jobService.getAllFilterJobs(params);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchAllJobCodes = createAsyncThunk<ApiResponse<JobCodesDto[]>>(
    "jobs/fetchAllCodes",
    async (_, {rejectWithValue}) => {
        try {
           return await jobService.getAllJobCodes();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchJob = createAsyncThunk<ApiResponse<GetJobDto>, string>(
    "jobs/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await jobService.getJob(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const createJob = createAsyncThunk<ApiResponse<number>, CreateJobDto>(
    "jobs/create",
    async (dto: CreateJobDto, {rejectWithValue}) => {
        try {
            return await jobService.createJob(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const updateJob = createAsyncThunk<ApiResponse<number>, EditJobDto>(
    "jobs/edit",
    async (dto: EditJobDto, {rejectWithValue}) => {
        try {
            return await jobService.updateJob(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const deleteJob = createAsyncThunk<ApiResponse<number>, number>(
    "jobs/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await jobService.deleteJob(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const setJobStatus = createAsyncThunk<ApiResponse<number>, SetJobStatusDto>(
    "jobs/setStatus",
    async (dto: SetJobStatusDto, {rejectWithValue}) => {
        try {
            return  await jobService.setJobStatus(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);