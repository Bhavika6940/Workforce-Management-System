import apiClient from "../../infrastructure/api/apiClient";
import type { ApiResponse } from "../../domain/shared/apiResponse";
import type { GetRoleDto } from "../../domain/dto/role.dto";

export const roleService = {
  getRoles:  async () : Promise<ApiResponse<GetRoleDto[]>> => {
    const res = await apiClient.get<ApiResponse<GetRoleDto[]>>("/api/role/get");
    return res.data;
  }
}