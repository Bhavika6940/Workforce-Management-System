import api from "../../infrastructure/api/apiClient";
import type { CreateUserDto, GetUserDto, UpdateUserDto } from "../../domain/dto/users/UserDto";
import type { User } from "../../domain/models/users/User";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const userService = {
    async getUsers(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<User>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<User>>>("/api/user/get", {params});
        return res.data;
    },

      async getUser(id: string) : Promise<ApiResponse<GetUserDto>> {
        const res = await api.get<ApiResponse<GetUserDto>>(`/api/user/get/${id}`);
        return res.data;
    },

    async createUser(dto: CreateUserDto) : Promise<ApiResponse<number>> {
        const res = await api.post<ApiResponse<number>>("/user/add", dto);
        return res.data;
    },

    async updateUser(dto: UpdateUserDto) : Promise<ApiResponse<number>> {
        const res = await api.put<ApiResponse<number>>("/user/update", dto);
        return res.data;
    },

    async deleteUser(id: number) : Promise<ApiResponse<number>> {
        const res = await api.delete<ApiResponse<number>>(`/user/delete/${id}`);
        return res.data;
    }
};