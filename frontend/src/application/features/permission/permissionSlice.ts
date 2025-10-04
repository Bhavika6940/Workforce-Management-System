import { createSlice } from "@reduxjs/toolkit";
import { fetchPermissions } from "./permissionThunk";

export interface PermissionState {
    permissions: string[];
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

export const initialState: PermissionState = {
    permissions: [],
    success: false,
    message: null,
    loading: false,
    error: false,
}

const permissionSlice = createSlice({
    name:"permissions",
    initialState,
    reducers: {
        clearSelectedPermission(state) {
            state.permissions = [];
        } 
    },
    extraReducers: (builder) => {
        builder
        //Fetch Permissions
        .addCase(fetchPermissions.pending, (state) => {
            state.loading = true;
        })
        .addCase(fetchPermissions.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.permissions = action.payload.data;
        })
        .addCase(fetchPermissions.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { clearSelectedPermission } = permissionSlice.actions;
export default permissionSlice.reducer;