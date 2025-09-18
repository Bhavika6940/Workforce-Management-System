import apiClient from "../../infrastructure/api/apiClient";
import type { ApiResponse } from "../../domain/shared/apiResponse";
import type { GetMenuDto } from "../../domain/dto/menu.dto";

export const menuService = {
  getMenus:  async () : Promise<ApiResponse<GetMenuDto[]>> => {
    const res = await apiClient.get<ApiResponse<GetMenuDto[]>>("/api/menu/get");
    return res.data;
  }
}