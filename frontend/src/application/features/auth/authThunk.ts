import { createAsyncThunk } from "@reduxjs/toolkit";
import type { LoginFormData } from "../../../domain/validations/loginSchema";
import { loginService } from "../../../infrastructure/services/authService";
import type { ResetPasswordDto } from "../../../domain/dto/auth.dto";

export const loginUser = createAsyncThunk("auth/loginUser", 
    async(loginFormData : LoginFormData, {rejectWithValue}) => {
        try {
            return await loginService.login(loginFormData);
        } 
        catch (error : any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const refreshTokenUser = createAsyncThunk("auth/refreshTokenUser", 
    async(_, {rejectWithValue}) => {
        try {
            return await loginService.refreshToken();
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);

export const resetPasswordUser = createAsyncThunk("auth/resetPasswordUser", async(resetPasswordDto : ResetPasswordDto, {rejectWithValue}) => {
    try {
        return await loginService.resetPassword(resetPasswordDto);
    } catch (error: any) {
        return rejectWithValue(error.message);
    }
});