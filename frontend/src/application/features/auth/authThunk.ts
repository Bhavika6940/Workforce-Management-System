import { createAsyncThunk } from "@reduxjs/toolkit";
import { login, resetPassword, refreshToken } from "../../../infrastructure/services/auth/authService";
import LoginDto from "../../../domain/models/Auth/LoginDto";
import ResetPasswordDto from "../../../domain/models/Auth/ResetPasswordDto";

export const loginUser = createAsyncThunk("auth/loginUser", 
    async(loginDto : LoginDto, {rejectWithValue}) => {
        try {
            return await login(loginDto);
        } 
        catch (error : any) {
            return rejectWithValue(error.response?.data?.message || error.message);    
        }
    }
);

export const refreshTokenUser = createAsyncThunk("auth/refreshTokenUser", 
    async(_, {rejectWithValue}) => {
        try {
            return await refreshToken();
        } 
        catch (error: any) {
            return rejectWithValue(error.response?.data?.message || error.message);    
        }
    }
);

export const resetPasswordUser = createAsyncThunk("auth/resetPasswordUser", async(resetPasswordDto : ResetPasswordDto, {rejectWithValue}) => {
    try {
        const response = await resetPassword(resetPasswordDto);
        return response;
    } catch (error: any) {
        return rejectWithValue(error.response?.data?.message || error.message);
    }
});