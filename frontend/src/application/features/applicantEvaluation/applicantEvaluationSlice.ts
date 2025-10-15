import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import { fetchAllFilterApplicantEvaluations, fetchAllEvaluatedApplicants, fetchApplicantEvaluation, changeApplicantEvaluation, createApplicantEvaluation, updateApplicantEvaluation, deleteApplicantEvaluation} from "./applicantEvaluationThunk";
import type { GetAllApplicantEvaluationsDto, GetAllEvaluatedApplicants, GetApplicantEvaluationDto } from "../../../domain/dto/applicantEvaluation.dto";

export interface ApplicantEvaluationState {
    applicantEvaluations: GetAllApplicantEvaluationsDto[];
    evaluatedApplicants: GetAllEvaluatedApplicants[];
    selectedApplicantEvaluation: GetApplicantEvaluationDto | null;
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

export const initialState: ApplicantEvaluationState = {
    applicantEvaluations: [],
    evaluatedApplicants: [],
    selectedApplicantEvaluation: null,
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

const applicantEvaluationSlice = createSlice({
    name:"applicantEvaluations",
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
        clearSelectedApplicantEvaluation(state) {
            state.selectedApplicantEvaluation = null;
        } 
    },
    extraReducers: (builder) => {
        builder
        //Fetch All
        .addCase(fetchAllFilterApplicantEvaluations.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllFilterApplicantEvaluations.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data; 
            state.applicantEvaluations = apiData.data;
            state.totalCount = apiData.totalCount;
            state.pageNumber =apiData.pageNumber;
            state.pageSize = apiData.pageSize;
        })
        .addCase(fetchAllFilterApplicantEvaluations.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch All Evaluated Applicants
        .addCase(fetchAllEvaluatedApplicants.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllEvaluatedApplicants.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.evaluatedApplicants = action.payload.data;
        })
        .addCase(fetchAllEvaluatedApplicants.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchApplicantEvaluation.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchApplicantEvaluation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedApplicantEvaluation = action.payload.data;
        })
        .addCase(fetchApplicantEvaluation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Change Status
        .addCase(changeApplicantEvaluation.pending, (state) => {
            state.loading = true;
        })
        .addCase(changeApplicantEvaluation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(changeApplicantEvaluation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createApplicantEvaluation.pending, (state) => {
            state.loading = true;
        })
        .addCase(createApplicantEvaluation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(createApplicantEvaluation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateApplicantEvaluation.pending, (state) => {
            state.loading = true;
        })
        .addCase(updateApplicantEvaluation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateApplicantEvaluation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteApplicantEvaluation.pending, (state) => {
            state.loading = true;
        })
        .addCase(deleteApplicantEvaluation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteApplicantEvaluation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPageNumber, setPageSize, setSearchTerm, clearSelectedApplicantEvaluation } = applicantEvaluationSlice.actions;
export default applicantEvaluationSlice.reducer;