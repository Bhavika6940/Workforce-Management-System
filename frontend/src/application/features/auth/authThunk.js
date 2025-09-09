import { createAsyncThunk } from "@reduxjs/toolkit";
import { login, resetPassword, refreshToken } from "../../../infrastructure/services/auth/authService";

export const loginUser = createAsyncThunk("auth/loginUser", 
    async(loginDto, {rejectWithValue}) => {
        try {
            return await login(loginDto);
        } 
        catch (error) {
            return rejectWithValue(error.response?.data?.message || error.message);    
        }
    }
);

export const refreshTokenUser = createAsyncThunk("auth/refreshTokenUser", 
    async(_, {rejectWithValue}) => {
        try {
            return await refreshToken();
        } 
        catch (error) {
            return rejectWithValue(error.response?.data?.message || error.message);    
        }
    }
);

export const resetPasswordUser = createAsyncThunk("auth/resetPasswordUser", async(resetPasswordDto, {rejectWithValue}) => {
    try {
        const response = await resetPassword(resetPasswordDto);
        return response;
    } catch (error) {
        return rejectWithValue(error.response?.data?.message || error.message);
    }
});