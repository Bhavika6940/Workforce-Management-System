import apiClient from "../../infrastructure/api/apiClient";
import type { Menu } from "../../domain/models/menu/Menu";
import type { ApiResponse } from "../../domain/shared/apiResponse";

export const menuService = {
  getMenus:  async () : Promise<ApiResponse<Menu[]>> => {
    const res = await apiClient.get<ApiResponse<Menu[]>>("/api/menu/get");
    return res.data;
  }
}