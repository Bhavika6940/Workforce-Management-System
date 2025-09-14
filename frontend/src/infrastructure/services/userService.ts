import api from "../../infrastructure/api/apiClient";
import type { CreateUserDto, UpdateuserDto } from "../../domain/dto/users/UserDto";
import type { User } from "../../domain/models/users/User";
import type { ApiResponse, PaginatedResponse, PaginatedApiParams } from "../../domain/shared/apiResponse";

export const userService = {
    async getUsers(params: PaginatedApiParams) : Promise<ApiResponse<PaginatedResponse<User>>> {
        const res = await api.get<ApiResponse<PaginatedResponse<User>>>("/api/user/get", {params});
        return res.data;
    },

    async createUser(dto: CreateUserDto) : Promise<User> {
        const res = await api.post<User>("/user/add", dto);
        return res.data;
    },

    async updateUser(dto: UpdateuserDto) : Promise<User> {
        const res = await api.put<User>("/user/update", dto);
        return res.data;
    },

    async deleteUser(id: number) : Promise<void> {
        await api.delete(`/user/${id}`);
    }
};