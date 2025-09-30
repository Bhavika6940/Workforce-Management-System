import { createSlice } from "@reduxjs/toolkit";
import type { GetDashboardDto } from "../../../domain/dto/dashboard.dto";
import { fetchDashboard } from "./dashboardThunk";

export interface DashboardState {
    modules: GetDashboardDto["modules"];
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

export const initialState: DashboardState = {
    modules: [],
    success: false,
    message: null,
    loading: false,
    error: false,
}

const dashboardSlice = createSlice({
    name:"dashboard",
    initialState,
    reducers: {},
    extraReducers: (builder) => {
        builder
        .addCase(fetchDashboard.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(fetchDashboard.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.modules = action.payload.data.modules;
        })
        .addCase(fetchDashboard.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export default dashboardSlice.reducer;