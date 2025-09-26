import { createSlice } from "@reduxjs/toolkit";
import { fetchUploadResume, fetchViewResume, fetchDownloadResume } from "../resume/resumeThunk";

export interface ResumeState {
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

const initialState: ResumeState = {

    success: false,
    message: null,
    loading: false,
    error: false,
};

const resumeSlice = createSlice({
  name: "resume",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
        //Upload Resume
        .addCase(fetchUploadResume.pending, (state) => {
                state.loading = true;
        })
        .addCase(fetchUploadResume.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(fetchUploadResume.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //View Resume
        .addCase(fetchViewResume.pending, (state) => {
                state.loading = true;
        })
        .addCase(fetchViewResume.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload;
        })
        .addCase(fetchViewResume.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Download Resume
        .addCase(fetchDownloadResume.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchDownloadResume.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload;
        })
        .addCase(fetchDownloadResume.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
  },
});

export default resumeSlice.reducer;
