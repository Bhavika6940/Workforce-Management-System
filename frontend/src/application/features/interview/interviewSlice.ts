import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import { fetchAllFilterInterviews, createInterview, updateInterview, deleteInterview, fetchInterview, fetchAllInterviews, addInterviewFeedback } from "./interviewThunk";
import type { GetAllFilterInterviewsDto, GetAllInterviewsDto, GetInterviewDto, InterviewFeedbackDto } from "../../../domain/dto/interview.dto";

export interface InterviewState {
    interviews: GetAllFilterInterviewsDto[];
    allInterviews: GetAllInterviewsDto[];
    selectedInterview: GetInterviewDto | null;
    interviewFeedback : InterviewFeedbackDto | null;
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

export const initialState: InterviewState = {
    interviews: [],
    allInterviews: [],
    selectedInterview: null,
    interviewFeedback: null,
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

const interviewSlice = createSlice({
    name:"interviews",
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
        clearSelectedInterview(state) {
            state.selectedInterview = null;
        }
    },
    extraReducers: (builder) => {
        builder
        //Fetch All Filter Interviews
        .addCase(fetchAllFilterInterviews.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllFilterInterviews.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data; 
            state.interviews = apiData.data;
            state.totalCount = apiData.totalCount;
            state.pageNumber =apiData.pageNumber;
            state.pageSize = apiData.pageSize;
        })
        .addCase(fetchAllFilterInterviews.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch All Interviews
        .addCase(fetchAllInterviews.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(fetchAllInterviews.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.allInterviews = action.payload.data;
        })
        .addCase(fetchAllInterviews.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchInterview.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(fetchInterview.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedInterview = action.payload.data;
        })
        .addCase(fetchInterview.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Interview Feedback
        .addCase(addInterviewFeedback.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(addInterviewFeedback.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(addInterviewFeedback.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createInterview.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(createInterview.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(createInterview.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateInterview.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(updateInterview.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateInterview.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteInterview.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(deleteInterview.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteInterview.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPageNumber, setPageSize, setSearchTerm, clearSelectedInterview } = interviewSlice.actions;
export default interviewSlice.reducer;