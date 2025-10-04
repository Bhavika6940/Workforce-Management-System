import api from "../../infrastructure/api/apiClient";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const permissionService = {
    async getPermissions() : Promise<ApiResponse<string[]>> {
        const res = await api.get<ApiResponse<string[]>>("/api/permission/get");
        return res.data;
    }
}