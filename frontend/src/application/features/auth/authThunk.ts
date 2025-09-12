import { createAsyncThunk } from "@reduxjs/toolkit";
import { login, resetPassword, refreshToken } from "../../../infrastructure/services/auth/authService";
import ResetPasswordDto from "../../../domain/models/Auth/ResetPasswordDto";
import type { LoginFormData } from "../../../domain/validations/loginSchems";

export const loginUser = createAsyncThunk("auth/loginUser", 
    async(loginFormData : LoginFormData, {rejectWithValue}) => {
        try {
            return await login(loginFormData);
        } 
        catch (error : any) {
            return rejectWithValue(error.message);    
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