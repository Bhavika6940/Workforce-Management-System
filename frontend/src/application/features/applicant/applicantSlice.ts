import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import { fetchAllFilterApplicants, createApplicant, updateApplicant, deleteApplicant, fetchApplicant, linkApplicant, trackApplicant, fetchAllApplicant, fetchAllLinkedJobApplicants, changeApplicantStatus } from "./applicantThunk";
import type { GetAllApplicantsDto, GetAllFilterApplicantsDto, GetAllLinkedJobApplicantsDto, GetApplicantDto, TrackApplicantDto } from "../../../domain/dto/applicant.dto";

export interface ApplicantState {
    applicants: GetAllFilterApplicantsDto[];
    allApplicants: GetAllApplicantsDto [];
    allLinkedJobApplicants: GetAllLinkedJobApplicantsDto[];
    selectedApplicant: GetApplicantDto | null;
    trackSelectedApplicant: TrackApplicantDto | null;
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

export const initialState: ApplicantState = {
    applicants: [],
    allApplicants: [],
    allLinkedJobApplicants: [],
    selectedApplicant: null,
    trackSelectedApplicant: null,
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

const applicantSlice = createSlice({
    name:"applicants",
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
        clearSelectedApplicant(state) {
            state.selectedApplicant = null;
        } 
    },
    extraReducers: (builder) => {
        builder
        //Fetch All Filter Applicant
        .addCase(fetchAllFilterApplicants.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllFilterApplicants.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data; 
            state.applicants = apiData.data;
            state.totalCount = apiData.totalCount;
            state.pageNumber =apiData.pageNumber;
            state.pageSize = apiData.pageSize;
        })
        .addCase(fetchAllFilterApplicants.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch All Applicants
        .addCase(fetchAllApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.allApplicants = action.payload.data; 
        })
        .addCase(fetchAllApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        // Fetch All linked Job Applicant
        .addCase(fetchAllLinkedJobApplicants.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchAllLinkedJobApplicants.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.allLinkedJobApplicants = action.payload.data; 
        })
        .addCase(fetchAllLinkedJobApplicants.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedApplicant = action.payload.data;
        })
        .addCase(fetchApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Link 
        .addCase(linkApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(linkApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(linkApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Change Status 
        .addCase(changeApplicantStatus.pending, (state) => {
            state.loading = true;
        })
        .addCase(changeApplicantStatus.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(changeApplicantStatus.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Track 
        .addCase(trackApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(trackApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.trackSelectedApplicant = action.payload.data;
        })
        .addCase(trackApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(createApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(createApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(updateApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteApplicant.pending, (state) => {
            state.loading = true;
        })
        .addCase(deleteApplicant.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteApplicant.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPageNumber, setPageSize, setSearchTerm, clearSelectedApplicant } = applicantSlice.actions;
export default applicantSlice.reducer;