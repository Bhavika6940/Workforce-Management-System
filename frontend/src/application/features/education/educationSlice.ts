import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import { fetchByApplicantId, fetchEducation, createEducation, updateEducation, deleteEducation } from "./educationThunk";
import type { GetEducationDto } from "../../../domain/dto/education.dto";

export interface EducationState {
    educationByApplicantId: GetEducationDto[];
    selectedEducation: GetEducationDto | null;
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

export const initialState: EducationState = {
    educationByApplicantId: [],
    selectedEducation: null,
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

const educationSlice = createSlice({
    name:"educations",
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
        clearEducationByApplicantId(state) {
            state.educationByApplicantId = [];
        }
    },
    extraReducers: (builder) => {
        builder
         //Fetch By Applicant Id
        .addCase(fetchByApplicantId.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(fetchByApplicantId.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.educationByApplicantId = action.payload.data;
        })
        .addCase(fetchByApplicantId.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Fetch Single
        .addCase(fetchEducation.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(fetchEducation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedEducation = action.payload.data;
        })
        .addCase(fetchEducation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Create
        .addCase(createEducation.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(createEducation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(createEducation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
         //Update
        .addCase(updateEducation.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(updateEducation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(updateEducation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Delete
        .addCase(deleteEducation.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(deleteEducation.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedId = action.payload.data;
        })
        .addCase(deleteEducation.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { setPageNumber, setPageSize, setSearchTerm, clearEducationByApplicantId } = educationSlice.actions;
export default educationSlice.reducer;