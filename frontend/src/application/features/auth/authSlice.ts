import { createSlice } from "@reduxjs/toolkit";
import { loginUser, resetPasswordUser, refreshTokenUser } from "./authThunk";
import { AuthStorage } from "../../../infrastructure/services/auth/authStorage";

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
    }
    },
    extraReducers: (builder) => {
        //login User
        builder.addCase(loginUser.pending, (state) => {
            state.loading = true;
        })  
        .addCase(loginUser.fulfilled, (state, action) => {
            state.loading = false;
            state.success = true;
            state.accessToken = action.payload.accessToken;
            state.refreshToken = action.payload.refreshToken;
            state.message = action.payload.message;

            //add token to local storage
            AuthStorage.save({
                accessToken: action.payload.accessToken,
                refreshToken: action.payload.refreshToken
           });
        })
        .addCase(loginUser.rejected, (state, action) => {
            state.loading = false;
            state.error = true;
            state.message = action.payload as string;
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
            state.accessToken = action.payload.accessToken;
            state.refreshToken = action.payload.refreshToken;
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