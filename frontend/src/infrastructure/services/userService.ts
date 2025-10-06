import api from "../../infrastructure/api/apiClient";
import type { GetAllFilterUsersDto, GetUserDto, CreateUserDto, EditUserDto, GetAllUsersDto } from "../../domain/dto/user.dto";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const userService = {
    async getAllFilterUsers(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<GetAllFilterUsersDto>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<GetAllFilterUsersDto>>>("/api/user/get", {params});
        return res.data;
    },

    async getUsersByRoles(roleNames: string[]) : Promise<ApiResponse<GetAllUsersDto[]>> {
        const params = new URLSearchParams();
        roleNames.forEach(r => params.append("roleNames", r));

        const res = await api.get<ApiResponse<GetAllUsersDto[]>>(`/api/user/get/by-roles?${params.toString()}`);
        return res.data;
    },

    async getUser(id: string) : Promise<ApiResponse<GetUserDto>> {
        const res = await api.get<ApiResponse<GetUserDto>>(`/api/user/get/${id}`);
        return res.data;
    },

    async createUser(dto: CreateUserDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/api/user/add", dto);
        return res.data;
    },

    async updateUser(dto: EditUserDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/api/user/update", dto);
        return res.data;
    },

    async deleteUser(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/api/user/delete/${id}`);
        return res.data;
    }
};