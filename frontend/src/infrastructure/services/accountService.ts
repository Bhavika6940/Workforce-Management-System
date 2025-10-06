import api from "../../infrastructure/api/apiClient";
import type { GetUserDto } from "../../domain/dto/user.dto";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const accountService = {
    async getProfileByUserId(id: string) : Promise<ApiResponse<GetUserDto>> {
        const res = await api.get<ApiResponse<GetUserDto>>(`/api/account/user-profile/get/${id}`);
        return res.data;
    }
}