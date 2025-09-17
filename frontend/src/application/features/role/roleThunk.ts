import { createAsyncThunk } from "@reduxjs/toolkit";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import { roleService } from "../../../infrastructure/services/roleService";
import type { GetRoleDto } from "../../../domain/dto/role.dto";

export const fetchRoles = createAsyncThunk<ApiResponse<GetRoleDto[]>>(
    "roles/fetchAll",
    async (_, {rejectWithValue}) => {
        try {
            return await roleService.getRoles();
        } 
        catch (error: any) {
            return rejectWithValue(error.message);    
        }
    }
);