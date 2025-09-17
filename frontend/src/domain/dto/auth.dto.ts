export interface LoginResponseDto {
    accessToken: string;
    refreshToken: string;
}


export interface ResetPasswordDto {
    username: string;
    newPassword: string;
}