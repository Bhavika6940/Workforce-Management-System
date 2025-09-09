import apiClient from "../api/apiClient";

export const getMenu = async () => {
    const response = await apiClient.get("/api/menu/get");
    return response.data.data;
}