import { createAsyncThunk } from "@reduxjs/toolkit";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { menuService } from "../../../infrastructure/services/menuService";
import type { GetMenuDto } from "../../../domain/dto/menu.dto";

export const fetchMenus = createAsyncThunk<ApiResponse<GetMenuDto[]>>(
    "menus/fetchAll",
    async (_, {rejectWithValue}) => {
        try {
            return await menuService.getMenus();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);