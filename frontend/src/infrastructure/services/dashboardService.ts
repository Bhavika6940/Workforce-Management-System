import api from "../../infrastructure/api/apiClient";
import type { GetDashboardDto } from "../../domain/dto/dashboard.dto";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const dashbardService = {
    async getDashbaord() : Promise<ApiResponse<GetDashboardDto>> {
        const res = await api.get<ApiResponse<GetDashboardDto>>("/api/dashboard/get");
        return res.data;
    },
}