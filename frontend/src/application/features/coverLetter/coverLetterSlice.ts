import { createSlice } from "@reduxjs/toolkit";
import { fetchUploadCoverLetter, fetchViewCoverLetter, fetchDownloadCoverLetter } from "../coverLetter/coverLetterThunk";

export interface CoverLetterState {
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

const initialState: CoverLetterState = {

    success: false,
    message: null,
    loading: false,
    error: false,
};

const coverLetterSlice = createSlice({
  name: "coverLetter",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
        //Upload CoverLetter
        .addCase(fetchUploadCoverLetter.pending, (state) => {
                state.loading = true;
        })
        .addCase(fetchUploadCoverLetter.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(fetchUploadCoverLetter.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //View CoverLetter
        .addCase(fetchViewCoverLetter.pending, (state) => {
                state.loading = true;
        })
        .addCase(fetchViewCoverLetter.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload;
        })
        .addCase(fetchViewCoverLetter.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Download CoverLetter
        .addCase(fetchDownloadCoverLetter.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchDownloadCoverLetter.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload;
        })
        .addCase(fetchDownloadCoverLetter.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
  },
});

export default coverLetterSlice.reducer;
