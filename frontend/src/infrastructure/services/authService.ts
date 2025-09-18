import api from "../../infrastructure/api/apiClient";
import { AuthStorage } from "../../infrastructure/storage/authStorage";
import type { LoginFormData } from "../../domain/validations/loginSchema";
import type { ApiResponse } from "../../domain/shared/apiResponse";
import type { LoginResponseDto, ResetPasswordDto } from "../../domain/dto/auth.dto";
import type { ForgotPasswordFormData } from "../../domain/validations/forgotPasswordSchema";

export const loginService = {
    async login(loginFormData : LoginFormData) : Promise<ApiResponse<LoginResponseDto>> {
        const res = await api.post<ApiResponse<LoginResponseDto>>("/api/auth/login", loginFormData);
        return res.data;
    },

    async forgotPassword(forgotPasswordFormData : ForgotPasswordFormData) : Promise<ApiResponse<string>> {
        const res = await api.post<ApiResponse<string>>("/api/auth/forgot-password", forgotPasswordFormData);
        return res.data;
    },

    async resetPassword (resetPasswordDto : ResetPasswordDto)  : Promise<ApiResponse<string>> {
        const res = await api.post<ApiResponse<string>>("/api/auth/reset-password", resetPasswordDto);
        return res.data;
    },

    async logout() {
        const res = await api.post("/api/auth/logout");
        return res.data;
    },

    async refreshToken (): Promise<ApiResponse<LoginResponseDto>> {
        const stored = AuthStorage.load();
        if(!stored?.refreshToken) throw new Error("No refresh token found");

        const res = await api.post<ApiResponse<LoginResponseDto>>("/api/auth/refresh-token", {refreshToken: stored.refreshToken});
        return res.data;
    }
}