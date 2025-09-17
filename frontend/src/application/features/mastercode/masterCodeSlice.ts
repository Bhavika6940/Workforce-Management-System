import { createSlice } from "@reduxjs/toolkit";
import { fetchMasterCodes } from "./masterCodeThunk"
import type { GetMasterCodeDto } from "../../../domain/dto/mastercode.dto";

export interface MasterCodeState {
  masterCodes: GetMasterCodeDto[];
  loading: boolean;
  error: boolean;
  message: string | null;
}

const initialState: MasterCodeState = {
  masterCodes: [],
  loading: false,
  error: false,
  message: null
};

const masterCodeSlice = createSlice({
    name: "masterCode",
    initialState,
    reducers: {},
    extraReducers: (builder) => {
        builder.addCase(fetchMasterCodes.pending, (state) => {
            state.loading = true;
        }).addCase(fetchMasterCodes.fulfilled, (state, action) => {
            state.loading = false;
            state.masterCodes = action.payload.data;
        }).addCase(fetchMasterCodes.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
        })
    }
})

export default masterCodeSlice.reducer;