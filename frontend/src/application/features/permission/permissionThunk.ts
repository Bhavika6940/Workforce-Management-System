import { createAsyncThunk } from "@reduxjs/toolkit";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { permissionService } from "../../../infrastructure/services/permissionService";

export const fetchPermissions = createAsyncThunk<ApiResponse<string[]>>(
    "permissions/fetchPermission",
    async (_, {rejectWithValue}) => {
        try {
           return await permissionService.getPermissions();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);