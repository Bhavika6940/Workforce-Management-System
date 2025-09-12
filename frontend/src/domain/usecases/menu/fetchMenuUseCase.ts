import { menuService } from "../../../infrastructure/services/menu/menuService";
import type { Menu } from "../../models/Menu/Menu";

export const fetchMenuUseCase = async () : Promise<Menu[]> => {
    return await menuService.getMenus();
}