import { menuService } from "../../infrastructure/services/menu/menuService";
import type { Menu } from "../models/Menu/Menu";

export const fetchMenu = async () : Promise<Menu[]> => {
    return await menuService.getMenus();
}