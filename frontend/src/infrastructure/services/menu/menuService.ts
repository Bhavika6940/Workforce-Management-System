import apiClient from "../../api/apiClient";
import type { Menu } from "../../../domain/models/Menu/Menu";

export const menuService = {
  getMenus:  async () : Promise<Menu[]> => {
    const response = await apiClient.get("/api/menu/get");
    return response.data.data;
  }
}