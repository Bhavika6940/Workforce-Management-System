import { createAsyncThunk } from "@reduxjs/toolkit";
import type { LoginFormData } from "../../../domain/validations/loginSchema";
import { loginService } from "../../../infrastructure/services/authService";
import type { ForgotPasswordFormData } from "../../../domain/validations/forgotPasswordSchema";
import type { ResetPasswordFormData } from "../../../domain/validations/resetPasswordSchema";

export const loginUser = createAsyncThunk("auth/loginUser", 
    async(loginFormData : LoginFormData, {rejectWithValue}) => {
        try {
            return await loginService.login(loginFormData);
        } 
        catch (error : any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const refreshTokenUser = createAsyncThunk("auth/refreshTokenUser", 
    async(_, {rejectWithValue}) => {
        try {
            return await loginService.refreshToken();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const forgotPasswordUser = createAsyncThunk("auth/forgotPasswordUser", 
    async(forgotPasswordFormData : ForgotPasswordFormData, {rejectWithValue}) => {
        try {
            return await loginService.forgotPassword(forgotPasswordFormData);
        } 
        catch (error : any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const resetPasswordUser = createAsyncThunk("auth/resetPasswordUser", 
    async(resetPasswordFormData : ResetPasswordFormData, {rejectWithValue}) => {
        try {
            return await loginService.resetPassword(resetPasswordFormData);
        } 
        catch (error : any) {
            return rejectWithValue(error.message.message);    
        }
    }
);