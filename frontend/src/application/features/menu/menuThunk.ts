import { createAsyncThunk } from "@reduxjs/toolkit";
import type { Menu } from "../../../domain/models/menu/Menu";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { menuService } from "../../../infrastructure/services/menuService";

export const fetchMenus = createAsyncThunk<ApiResponse<Menu[]>>(
    "menus/fetchAll",
    async (_, {rejectWithValue}) => {
        try {
            return await menuService.getMenus();
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);