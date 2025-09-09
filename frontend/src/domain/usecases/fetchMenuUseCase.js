import { getMenu } from "../../infrastructure/services/menuService";

export const fetchMenu = async () => {
    return await getMenu();
}