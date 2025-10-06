import { createSlice } from "@reduxjs/toolkit";
import type { GetUserDto } from "../../../domain/dto/user.dto";
import { fetchUserProfile } from "./accountThunk";

export interface AccountState {
    selectedUserProfile: GetUserDto | null;
    success: boolean;
    message: string | null;
    loading: boolean;
    error: boolean;
}

export const initialState: AccountState = {
    selectedUserProfile: null,
    success: false,
    message: null,
    loading: false,
    error: false,
}

const accountSlice = createSlice({
    name:"accounts",
    initialState,
    reducers: {
        clearSelectedUserProfile (state) {
            state.selectedUserProfile = null;
        }
    },
    extraReducers: (builder) => {
        builder    
        .addCase(fetchUserProfile.pending, (state) => {
            state.loading = true;
            state.error = false;
            state.success = false;
            state.message = null;
        })
        .addCase(fetchUserProfile.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.selectedUserProfile = action.payload.data;
        })
        .addCase(fetchUserProfile.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
    }
});

export const { clearSelectedUserProfile } = accountSlice.actions;
export default accountSlice.reducer;