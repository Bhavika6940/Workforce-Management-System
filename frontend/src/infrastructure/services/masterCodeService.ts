import api from "../../infrastructure/api/apiClient";
import type { GetAllMasterCodesDto, GetMasterCodeDto, CreateMasterCodeDto, EditMasterCodeDto, GetMasterCodeTypesDto } from "../../domain/dto/masterCode.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const masterCodeService = {
    async getFilterMasterCodes(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllMasterCodesDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllMasterCodesDto>>>("/api/masterCode/get", {params});
        return res.data;
    },

    async getAllCodeTypeMasterCodes() : Promise<ApiResponse<string[]>> {
        const res = await api.get<ApiResponse<string[]>>("/api/masterCode/types/get/all");
        return res.data;
    },

    async getCodeTypeMasterCodes(codeType: string) : Promise<ApiResponse<GetMasterCodeTypesDto[]>> {
        const res = await api.get<ApiResponse<GetMasterCodeTypesDto[]>>("/api/masterCode/types/get", { params: { codeType }});
        return res.data;
    },

    async getMasterCode(id: string) : Promise<ApiResponse<GetMasterCodeDto>> {
        const res = await api.get<ApiResponse<GetMasterCodeDto>>(`/api/masterCode/get/${id}`);
        return res.data;
    },

    async createMasterCode(dto: CreateMasterCodeDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/masterCode/add", dto);
        return res.data;
    },

    async updateMasterCode(dto: EditMasterCodeDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/masterCode/update", dto);
        return res.data;
    },

    async deleteMasterCode(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/masterCode/delete/${id}`);
        return res.data;
    }
};