import api from "../../infrastructure/api/apiClient";
import type { GetAllRolesDto, GetRoleDto, CreateRoleDto, EditRoleDto } from "../../domain/dto/role.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const roleService = {
    async getRoles() : Promise<ApiResponse<GetAllRolesDto[]>> {
        const res = await api.get<ApiResponse<GetAllRolesDto[]>>("/api/role/get");
        return res.data;
    },

      async getRole(id: string) : Promise<ApiResponse<GetRoleDto>> {
        const res = await api.get<ApiResponse<GetRoleDto>>(`/api/role/get/${id}`);
        return res.data;
    },

    async createRole(dto: CreateRoleDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/role/add", dto);
        return res.data;
    },

    async updateRole(dto: EditRoleDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/role/update", dto);
        return res.data;
    },

    async deleteRole(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/role/delete/${id}`);
        return res.data;
    }
};