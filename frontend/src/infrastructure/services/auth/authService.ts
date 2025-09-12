import api from "../../api/apiClient";
import { AuthStorage } from "./authStorage";
import type { LoginFormData } from "../../../domain/validations/loginSchems";
import ResetPasswordDto from "../../../domain/models/Auth/ResetPasswordDto";

export const login = async(loginFormData : LoginFormData) => {
    const response = await api.post("/api/auth/login", loginFormData);
    const { data, success, message } = response.data;
    return {
        accessToken: data?.accessToken,
        refreshToken: data?.refreshToken,
        success,
        message
    };
}

export const resetPassword = async (resetPasswordDto : ResetPasswordDto) => {
    const response = await api.post("/api/auth/reset-password", resetPasswordDto);
    const { data, success, message } = response.data;
    return {
        data,
        success,
        message
    };
}

export const logout = async() => {
   const response = await api.post("/api/auth/logout");
   return response;
}

export const refreshToken = async () => {
    const stored = AuthStorage.load();
    if(!stored?.refreshToken) throw new Error("No refresh token found");

    const response = await api.post("/api/auth/refresh-token", {refreshToken: stored.refreshToken});
    const { data, success, message } = response.data;
    
    return {
        accessToken: data?.accessToken,
        refreshToken: data?.refreshToken,
        success,
        message
    };
}