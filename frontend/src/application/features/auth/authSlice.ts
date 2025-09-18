import { createSlice } from "@reduxjs/toolkit";
import { loginUser, resetPasswordUser, refreshTokenUser, forgotPasswordUser } from "./authThunk";
import { AuthStorage } from "../../../infrastructure/storage/authStorage";

export interface User {
  username: string | null;
  role: string | null;
  profilePictureUrl?: string;
}

export interface AuthState {
  user: User;
  accessToken: string | null;
  refreshToken: string | null;
  success: boolean;
  message: string | null;
  loading: boolean;
  error: boolean;
}

const tokens = AuthStorage.load();

const initialState: AuthState = {
  user: {
    username: null,
    role: null,
    profilePictureUrl: '',
  },
  accessToken: tokens?.accessToken || null,
  refreshToken: tokens?.refreshToken || null,
  success: false,
  message: null,
  loading: false,
  error: false,
};

const authSlice = createSlice({
    name: "auth",
    initialState,
    reducers: {
    clearAuth: (state) => {
        state.user = initialState.user;
        state.accessToken = null;
        state.refreshToken = null;
        state.success = false;
        state.message = null;
        state.error = false;
        AuthStorage.clear(); //remove from storage
    },
    },
    extraReducers: (builder) => {
        //login User
        builder.addCase(loginUser.pending, (state) => {
            state.loading = true;
        })  
        .addCase(loginUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            
            const apiData = action.payload.data;
            state.accessToken = apiData.accessToken;
            state.refreshToken = apiData.refreshToken;
            state.message = action.payload.message;

            //add token to local storage
            AuthStorage.save({
                accessToken: apiData.accessToken,
                refreshToken: apiData.refreshToken
           });
        })
        .addCase(loginUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        //Forgot Password User
        .addCase(forgotPasswordUser.pending, (state) => {
            state.loading = true;
        })
        .addCase(forgotPasswordUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(forgotPasswordUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = (action.payload as any).message ?? "Invalid Input";
        })
        //Reset Password User
        .addCase(resetPasswordUser.pending, (state) => {
            state.loading = true;
        })
        .addCase(resetPasswordUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.message = action.payload.message;
        })
        .addCase(resetPasswordUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        })
        // Refresh Token User
        .addCase(refreshTokenUser.pending, (state) => {
            state.loading = true;
        })
        .addCase(refreshTokenUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;

            const apiData = action.payload.data;
            state.accessToken = apiData.accessToken;
            state.refreshToken = apiData.refreshToken;
            state.message = action.payload.message;

            AuthStorage.save({
                accessToken: state.accessToken,
                refreshToken: state.refreshToken,
            });
        })
        .addCase(refreshTokenUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
        });
    }
});

export const { clearAuth } = authSlice.actions;
export default authSlice.reducer;