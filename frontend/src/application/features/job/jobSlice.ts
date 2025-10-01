import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import { fetchAllFilterJobs, createJob, updateJob, deleteJob, fetchJob, setJobStatus, fetchAllJobCodes } from "./jobThunk";
import type { GetAllJobsDto, GetJobDto, JobCodesDto } from "../../../domain/dto/job.dto";

export interface JobState {
    jobs: GetAllJobsDto[];
    selectedJob: GetJobDto | null;
    allJobCodes : JobCodesDto[];
    selectedId: number;
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    searchTerm: string;
    sortBy: string;
    sortDirection: string;
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

export const initialState: JobState = {
    jobs: [],
    selectedJob: null,
    allJobCodes: [],
    selectedId: 0,
    totalCount: 0,
    pageNumber: 1,
    pageSize: 10,
    searchTerm: '',
    sortBy: 'id',
    sortDirection: 'asc',
    success: false,
    message: null,
    loading: false,
    error: false,
}

const jobSlice = createSlice({
    name:"jobs",
    initialState,
    reducers: {
        setPageNumber(state, action: PayloadAction<number>) {
            state.pageNumber = action.payload
        },
        setPageSize(state, action) {
            state.pageSize = action.payload
        },
        setSearchTerm(state, action : PayloadAction<string>) {
            state.searchTerm = action.payload;
        },
        clearSelectedJob(state) {
            state.selectedJob = null;
        } 
    },
    extraReducers: (builder) => {
        builder
        //Fetch All
        .addCase(fetchAllFilterJobs.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllFilterJobs.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data; 
            state.jobs = apiData.data;
            state.totalCount = apiData.totalCount;
            state.pageNumber =apiData.pageNumber;
            state.pageSize = apiData.pageSize;
        })
        .addCase(fetchAllFilterJobs.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchJob.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchJob.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedJob = action.payload.data;
        })
        .addCase(fetchJob.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Fetch Job Codes
        .addCase(fetchAllJobCodes.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllJobCodes.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.allJobCodes = action.payload.data;
        })
        .addCase(fetchAllJobCodes.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createJob.pending, (state) => {
            state.loading = true;
        })
        .addCase(createJob.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(createJob.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateJob.pending, (state) => {
            state.loading = true;
        })
        .addCase(updateJob.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateJob.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteJob.pending, (state) => {
            state.loading = true;
        })
        .addCase(deleteJob.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteJob.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Set Job Status
        .addCase(setJobStatus.pending, (state) => {
            state.loading = true;
        })
        .addCase(setJobStatus.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(setJobStatus.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPageNumber, setPageSize, setSearchTerm, clearSelectedJob } = jobSlice.actions;
export default jobSlice.reducer;