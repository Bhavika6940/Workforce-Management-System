import { createAsyncThunk } from "@reduxjs/toolkit";
import { roleService } from "../../../infrastructure/services/roleService";
import type { ApiResponse } from "../../../domain/shared/apiResponse";
import type { CreateRoleDto, GetAllRolesDto, GetRoleDto, EditRoleDto } from "../../../domain/dto/role.dto";

export const fetchAllRoles = createAsyncThunk<ApiResponse<GetAllRolesDto[]>, void>(
    "roles/fetchAll",
    async (_, {rejectWithValue}) => {
        try {
            return await roleService.getRoles();
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const fetchRole = createAsyncThunk<ApiResponse<GetRoleDto>, string>(
    "roles/fetchSingle",
    async (id, {rejectWithValue}) => {
        try {
           return await roleService.getRole(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const createRole = createAsyncThunk<ApiResponse<number>, CreateRoleDto>(
    "roles/create",
    async (dto: CreateRoleDto, {rejectWithValue}) => {
        try {
            return await roleService.createRole(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const updateRole = createAsyncThunk<ApiResponse<number>, EditRoleDto>(
    "roles/edit",
    async (dto: EditRoleDto, {rejectWithValue}) => {
        try {
            return await roleService.updateRole(dto);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);

export const deleteRole = createAsyncThunk<ApiResponse<number>, number>(
    "roles/delete",
    async (id: number, {rejectWithValue}) => {
        try {
            return  await roleService.deleteRole(id);
        } 
        catch (error: any) {
            return rejectWithValue(error.message.message);    
        }
    }
);