export interface LoginResponseDto {
    accessToken: string;
    refreshToken: string;
}

export interface ResetPasswordDto {
    token?: string | undefined;
    newPassword: string;
    confirmPassword: string;
}